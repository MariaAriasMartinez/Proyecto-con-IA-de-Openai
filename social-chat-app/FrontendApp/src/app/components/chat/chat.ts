import { Component, ChangeDetectorRef, OnInit, ElementRef, ViewChild, AfterViewChecked } from '@angular/core'; 
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { NgClass } from '@angular/common'; 
import { ChatService } from '../../services/chat/chat'; 
import { MarkdownComponent } from 'ngx-markdown';

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [FormsModule, RouterLink, NgClass, MarkdownComponent], 
  templateUrl: './chat.html',
  styleUrls: ['./chat.css']
})
export class ChatComponent implements OnInit, AfterViewChecked {
  
  // Atrapamos el contenedor de mensajes del HTML
  @ViewChild('scrollMe') private myScrollContainer!: ElementRef;

  messages: { text: string, sender: 'user' | 'bot' }[] = [];
  
  newMessage: string = '';
  isLoading: boolean = false;

  constructor(
    private chatService: ChatService,
    private cdr: ChangeDetectorRef 
  ) {}

  // Se ejecuta automáticamente al abrir el chat
  ngOnInit(): void {
    this.cargarHistorial();
  }

  // Se ejecuta cada vez que Angular detecta cambios en el HTML (ej: un nuevo mensaje)
  ngAfterViewChecked() {        
    this.scrollToBottom();        
  } 

  // Lógica para empujar el scroll hasta abajo
  private scrollToBottom(): void {
    try {
      this.myScrollContainer.nativeElement.scrollTop = this.myScrollContainer.nativeElement.scrollHeight;
    } catch(err) { }
  }

  cargarHistorial(): void {
    this.isLoading = true; // Spinner por si tarda la BD

    this.chatService.getHistory().subscribe({
      next: (historialDB) => {
        this.messages = []; 

        // Si el historial está vacío (usuario nuevo), ponemos el saludo inicial
        if (!historialDB || historialDB.length === 0) {
          this.messages.push({ 
            text: '¡Hola! Soy tu Fit AI Coach. ¿En qué te puedo ayudar hoy?', 
            sender: 'bot' 
          });
        } else {
          // Si hay historial, lo desglosamos
          historialDB.forEach(registro => {
            if (registro.message) {
              this.messages.push({ text: registro.message, sender: 'user' });
            }
            if (registro.response) {
              this.messages.push({ text: registro.response, sender: 'bot' });
            }
          });
        }
        
        this.isLoading = false;
        this.cdr.detectChanges(); // Despertamos a Angular para que pinte la lista
      },
      error: (err) => {
        console.error('Error cargando historial:', err);
        // Si falla, al menos mostramos el saludo inicial
        this.messages.push({ 
          text: '¡Hola! Soy tu Fit AI Coach. ¿En qué te puedo ayudar hoy?', 
          sender: 'bot' 
        });
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  enviarMensaje() {
    if (!this.newMessage.trim()) return;

    const userText = this.newMessage;
    
    this.messages.push({ text: userText, sender: 'user' });
    this.newMessage = ''; 
    this.isLoading = true; 

    this.chatService.sendMessage(userText).subscribe({
      next: (res) => {
        const textoDeLaIA = res.response || res.Response || 'Respuesta vacía.';

        this.messages.push({ text: textoDeLaIA, sender: 'bot' });
        this.isLoading = false;
        
        this.cdr.detectChanges(); 
      },
      error: (err) => {
        this.messages.push({ 
          text: 'Ups, parece que estoy sin aliento ahora mismo. Inténtalo de nuevo. 🏋️‍♂️', 
          sender: 'bot' 
        });
        this.isLoading = false;
        this.cdr.detectChanges(); 
      }
    });
  }
}