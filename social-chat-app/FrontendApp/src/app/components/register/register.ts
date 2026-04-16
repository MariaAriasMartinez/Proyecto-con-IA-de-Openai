import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth/auth'; 

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink], // Añadimos RouterLink para poder navegar
  templateUrl: './register.html', 
  styleUrls: ['./register.css']  
})
export class RegisterComponent {
  registerForm: FormGroup;
  errorMessage: string = '';
  successMessage: string = '';
  isLoading: boolean = false;

  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);

  constructor() {
    this.registerForm = this.fb.group({
      userName: ['', [Validators.required, Validators.minLength(3)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  onSubmit() {
    if (this.registerForm.valid) {
      this.isLoading = true;
      this.errorMessage = '';
      this.successMessage = '';

      console.log('Enviando datos...', this.registerForm.value);

      this.authService.register(this.registerForm.value).subscribe({
        next: (response) => {
          console.log('Servidor respondió OK:', response);
          this.isLoading = false;
          // Ponemos el mensaje ANTES que cualquier otra cosa
          this.successMessage = '✅ ¡Usuario creado con éxito! Espera un momento...';

          // No nos movemos de aquí en 4 segundos
          setTimeout(() => {
            this.router.navigate(['/login']);
          }, 4000);
        },
        error: (err) => {
          this.isLoading = false;
          console.error('Servidor respondió ERROR:', err);
          // Extraemos el error del Identity de C#
          this.errorMessage = err.error?.message || 'Error al crear la cuenta. Revisa los datos.';
        }
      });
    }
  }
}
