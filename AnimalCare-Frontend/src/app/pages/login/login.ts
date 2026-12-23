
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    FormsModule,
    RouterLink
  ],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  correo: string = '';
  contrasena: string = '';

  mostrarContrasena: boolean = false;
  recordarSesion: boolean = false;

  iniciarSesion(): void {

    if (!this.correo.trim() || !this.contrasena.trim()) {

      Swal.fire({
        icon: 'warning',
        title: 'Campos incompletos',
        text: 'Por favor, ingresa tu correo y contraseña.',
        confirmButtonColor: '#007F89'
      });

      return;
    }

    Swal.fire({
      icon: 'info',
      title: 'Autenticación pendiente',
      text: 'El formulario está preparado. Próximamente conectaremos el servicio de inicio de sesión con AnimalCare API.',
      confirmButtonColor: '#007F89'
    });

  }

  // MOSTRAR U OCULTAR CONTRASEÑA
  alternarContrasena(): void {
    this.mostrarContrasena = !this.mostrarContrasena;
  }

  // RECUPERAR CONTRASEÑA
  recuperarContrasena(): void {

    Swal.fire({
      icon: 'info',
      title: 'Recuperar contraseña',
      text: 'La recuperación de contraseña estará disponible próximamente.',
      confirmButtonColor: '#007F89'
    });

  }

}
