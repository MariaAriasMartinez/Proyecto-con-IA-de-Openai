import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink], // Importamos los módulos necesarios
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class LoginComponent {
  // Inicializamos el formulario
  loginForm: FormGroup;
  errorMessage: string = '';

  // Inyectamos las herramientas que necesitamos
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private router = inject(Router);

  constructor() {
    // Configuramos las reglas del formulario
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  // Método que se ejecuta al darle al botón "Entrar"
  onSubmit() {
    if (this.loginForm.valid) {
      this.authService.login(this.loginForm.value).subscribe({
        next: (response) => {
          console.log('Login correcto', response);
          localStorage.setItem('token', response.token || '');
          // Si va bien, lo mandamos a la página principal (Feed)
          this.router.navigate(['/feed']); 
        },
        error: (err) => {
          console.error('Error en el login', err);
          this.errorMessage = 'Email o contraseña incorrectos. Inténtalo de nuevo.';
        }
      });
    } else {
      // Si el formulario no es válido, marcamos los campos para que salgan en rojo
      this.loginForm.markAllAsTouched();
    }
  }
}