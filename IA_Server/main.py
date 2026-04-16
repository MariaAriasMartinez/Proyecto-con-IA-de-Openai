from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware 
from pydantic import BaseModel
from transformers import pipeline

app = FastAPI(title="Fit Smart AI Service")

# 1. Configuración de CORS para asegurar comunicación fluida con el ecosistema
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"], 
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# 2. Carga del Modelo Open Source en Local (Coste Cero por petición)
print("Cargando modelo de clasificación...")
classifier = pipeline("zero-shot-classification", model="facebook/bart-large-mnli")
print("¡Cerebro deportivo re-ajustado!")

class PostRequest(BaseModel):
    content: str

@app.get("/health")
def health_check():
    return {"status": "healthy", "message": "¡IA local funcionando a tope!"}

# 3. Endpoint principal de Gamificación para el Feed
@app.post("/analyze-post")
async def analyze_post(request: PostRequest):
    # Procesamiento semántico usando el modelo de HuggingFace
    candidate_labels = ["deporte", "comida sana", "comida basura", "sedentarismo"]
    res = classifier(request.content, candidate_labels)
    
    top_label = res['labels'][0]
    score = res['scores'][0]
    texto = request.content.lower().strip()

    # 4. Lógica Híbrida: Filtros rápidos por código (Ahorra procesamiento en tareas triviales)
    saludos_comunes = ["hola", "h", "buenas", "hey", "buenos dias", "buenos días", "que tal", "hello"]
    es_saludo = texto in saludos_comunes or (len(texto) < 15 and any(s in texto for s in saludos_comunes))

    palabras_vagas = ["no ", "sin ", "tumbado", "sofa", "sofá", "tele", "nada", "descanso"]
    es_vago = any(word in texto for word in palabras_vagas)

    puntos = 0
    feedback = ""

    # 5. Motor de Reglas de Negocio: Asignación de XP (Experiencia)
    if es_saludo:
        puntos = 0
        feedback = "¡Hola! 👋 Cuéntame algo de tu entrenamiento para sumar puntos."
        
    elif es_vago or top_label == "sedentarismo" or top_label == "comida basura":
        puntos = 0
        feedback = "¡Ánimo! 🚨 Hoy no sumamos puntos. ¡Mañana a tope con el ejercicio! 💪"
    
    elif top_label == "deporte":
        puntos = 40
        feedback = "¡Qué gran entreno! 💪 Tu cuerpo te lo agradecerá. ¡Sigue así!"
        
    elif top_label == "comida sana":
        puntos = 25
        feedback = "¡Buena elección! 🥦 Comer sano es combustible de calidad para tus metas."

    # 6. Sistema de Recompensa Bonus (Evalúa confianza de la IA o extensión del post)
    if puntos > 0 and (len(texto) > 40 or score > 0.8):
        puntos += 10
        feedback = "¡Nivel Dios! 🔥 " + feedback

    # 7. Serialización estricta de salida: JSON formateado para que C# lo consuma sin errores
    return {
        "ai_feedback": feedback,
        "points": puntos
    }

if __name__ == "__main__":
    import uvicorn
    # Se expone en el puerto 8000 para convivir pacíficamente con el microservicio del chat
    uvicorn.run(app, host="127.0.0.1", port=8000)