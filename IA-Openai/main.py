import os
from fastapi import FastAPI, HTTPException
from pydantic import BaseModel
from dotenv import load_dotenv
from typing import List, Optional
from crewai import Agent, Task, Crew, LLM

# Carga las variables de entorno (como la API Key de OpenAI)
load_dotenv()

app = FastAPI()

# 1. Configuración del LLM base (Modelo de OpenAI optimizado para coste/beneficio)
mi_llm = LLM(
    model="gpt-4o-mini",
    temperature=0.2
)

# 2. Modelos de datos para recibir el historial estructurado desde el Backend C#
class MessageHistory(BaseModel):
    role: str    # "user" o "assistant"
    content: str

class ChatRequest(BaseModel):
    prompt: str
    history: Optional[List[MessageHistory]] = []

@app.post("/api/chat")
async def chat_with_crew(request: ChatRequest):
    # 3. Preparación del contexto: Convertimos el historial en texto para inyectarlo a los agentes
    memoria_contexto = ""
    historial_str = ""
    
    if request.history:
        memoria_contexto = "\n".join([f"{m.role.upper()}: {m.content}" for m in request.history])
        historial_str = f"\n--- HISTORIAL DE CONVERSACIÓN RECIENTE ---\n{memoria_contexto}\n------------------------------------------\n"

    try:
        # =====================================================================
        # FASE 1: ENRUTAMIENTO INTELIGENTE (ROUTER AGENT)
        # =====================================================================
        
        # Agente rápido que solo decide el flujo (ahorra tokens y tiempo de respuesta)
        recepcionista = Agent(
            role='Clasificador de Intenciones',
            goal='Identificar si el usuario quiere charla general o asesoramiento fitness basándose en el historial y el mensaje actual.',
            backstory='Eres un asistente ultra-rápido. Tu único trabajo es decir si un mensaje es CHARLA o FITNESS.',
            llm=mi_llm,
            verbose=False 
        )

        tarea_clasificacion = Task(
            description=(
                f"{historial_str}"
                f"Analiza este NUEVO mensaje exacto del usuario: '{request.prompt}'.\n"
                "Teniendo en cuenta el contexto anterior (si lo hay):\n"
                "- Si es un saludo, despedida, o charla básica que no requiere a los expertos, responde 'CHARLA'.\n"
                "- Si pide dietas, rutinas, habla de su físico, o hace seguimiento de una recomendación anterior, responde 'FITNESS'."
            ),
            expected_output='ÚNICAMENTE la palabra CHARLA o FITNESS.',
            agent=recepcionista
        )

        crew_portero = Crew(agents=[recepcionista], tasks=[tarea_clasificacion], verbose=False)
        intencion = str(crew_portero.kickoff()).strip().upper()
        
        print(f"🤖 RECEPCIONISTA DICE: {intencion}")

        # Agente común que usaremos para ambos flujos (cohesión de personalidad)
        coach_motivador = Agent(
            role='Coach Motivacional y Coordinador Gfit',
            goal='Comunicarse con el usuario de forma empática, clara y súper motivadora.',
            backstory='Eres el rostro amable de la app Gfit. Tienes una energía contagiosa. Tu trabajo es estructurar mensajes fáciles de leer, con emojis y que dejen al usuario con ganas de comerse el mundo.',
            llm=mi_llm,
            verbose=True
        )

        # =====================================================================
        # FASE 2: EJECUCIÓN CONDICIONAL DE AGENTES (ARQUITECTURA DINÁMICA)
        # =====================================================================

        if "CHARLA" in intencion:
            # RUTA A: Flujo rápido y económico (Solo interviene el Coach)
            print("⚡ Ruta rápida activada. Respondiendo a la charla...")
            
            tarea_charla = Task(
                description=(
                    f"{historial_str}"
                    f"El usuario dice: '{request.prompt}'.\n"
                    "Respóndele de forma breve, natural y muy amigable. Si menciona algo del historial, tenlo en cuenta."
                ),
                expected_output='Una respuesta breve, amigable y con emojis.',
                agent=coach_motivador
            )
            
            crew_charla = Crew(agents=[coach_motivador], tasks=[tarea_charla], verbose=True)
            resultado = crew_charla.kickoff()
            
            return {"response": str(resultado)}

        else:
            # RUTA B: Flujo experto completo (Entrenador + Nutricionista + Coach)
            print("🏋️‍♂️ Ruta fitness activada. Llamando a los expertos...")
            
            entrenador = Agent(
                role='Entrenador Personal Senior',
                goal='Diseñar la mejor estrategia de entrenamiento físico para el usuario.',
                backstory='Eres un experto en biomecánica y fisiología. Tu enfoque es puramente físico: rutinas, ejercicios, prevención de lesiones y rendimiento deportivo.',
                llm=mi_llm,
                verbose=True
            )

            nutricionista = Agent(
                role='Nutricionista Deportivo Especializado',
                goal='Diseñar la mejor estrategia nutricional para complementar los objetivos del usuario.',
                backstory='Eres un dietista clínico y deportivo. Te enfocas exclusivamente en alimentación, hidratación y suplementos.',
                llm=mi_llm,
                verbose=True
            )

            tarea_entrenamiento = Task(
                description=(
                    f"{historial_str}"
                    f"El usuario dice: '{request.prompt}'.\n"
                    "Analiza su caso (y el historial si es relevante) y da tus recomendaciones exclusivas sobre entrenamiento."
                ),
                expected_output='Un listado de recomendaciones técnicas sobre ejercicios o cuidados físicos.',
                agent=entrenador
            )

            tarea_nutricion = Task(
                description=(
                    f"{historial_str}"
                    f"El usuario dice: '{request.prompt}'.\n"
                    "Analiza su caso (y el historial si es relevante) y da tus recomendaciones exclusivas sobre alimentación."
                ),
                expected_output='Un listado de recomendaciones técnicas sobre dieta o suplementación.',
                agent=nutricionista
            )

            tarea_final = Task(
                description=(
                    f"{historial_str}"
                    f"El mensaje actual y exacto del usuario fue: '{request.prompt}'.\n\n"
                    "1. Lee el historial para entender el contexto global.\n"
                    "2. Lee las recomendaciones de entrenamiento y de nutrición que te han pasado tus compañeros.\n"
                    "3. Filtra, sintetiza y redacta la respuesta final.\n"
                    "REGLAS: Usa un tono cercano y motivador. Estructura el texto con títulos, listas y negritas (Markdown). Añade una conclusión fuerte."
                ),
                expected_output='El mensaje definitivo, amigable y formateado que el usuario leerá en su pantalla.',
                agent=coach_motivador,
                context=[tarea_entrenamiento, tarea_nutricion] # El coach recibe el trabajo de los otros dos
            )

            gfit_crew = Crew(
                agents=[entrenador, nutricionista, coach_motivador],
                tasks=[tarea_entrenamiento, tarea_nutricion, tarea_final],
                verbose=True
            )

            resultado = gfit_crew.kickoff()
            
            return {"response": str(resultado)}

    except Exception as e:
        print(f"Error en CrewAI: {e}")
        raise HTTPException(status_code=500, detail="Error en el equipo de agentes")

if __name__ == "__main__":
    import uvicorn
    # Se expone en el puerto 5000 para evitar conflictos con el microservicio del Feed
    uvicorn.run(app, host="0.0.0.0", port=5000)