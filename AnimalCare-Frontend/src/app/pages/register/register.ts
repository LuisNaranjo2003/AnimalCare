
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UsuarioService } from '../../services/usuario';
import { Router } from '@angular/router';

import {
  FormBuilder,
  FormGroup,
  Validators,
  ReactiveFormsModule,
  AbstractControl,
  ValidationErrors
} from '@angular/forms';

import Swal from 'sweetalert2';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {

  registerForm: FormGroup;

  mostrarPassword = false;
  mostrarConfirmPassword = false;
  enviando = false;

  constructor(
    private fb: FormBuilder,
    private usuarioService: UsuarioService,
    private router: Router
  ) {

    this.registerForm = this.fb.group({

      nombreUsuario: [
        '',
        [
          Validators.required,
          Validators.minLength(4),
          Validators.maxLength(50)
        ]
      ],

      correo: [
        '',
        [
          Validators.required,
          Validators.email,
          Validators.maxLength(100)
        ]
      ],

      password: [
        '',
        [
          Validators.required,
          Validators.minLength(8),
          Validators.maxLength(100)
        ]
      ],

      confirmarPassword: [
        '',
        [
          Validators.required
        ]
      ]

    }, {
      validators: this.validarPassword
    });

  }

  // =====================================
  // VALIDAR QUE LAS CONTRASEÑAS COINCIDAN
  // =====================================

  validarPassword(control: AbstractControl): ValidationErrors | null {

    const password = control.get('password')?.value;
    const confirmarPassword = control.get('confirmarPassword')?.value;

    if (!password || !confirmarPassword) {
      return null;
    }

    return password === confirmarPassword
      ? null
      : { passwordNoCoincide: true };

  }

  // =====================================
  // ACCESO A LOS CONTROLES
  // =====================================

  get f() {
    return this.registerForm.controls;
  }

  // =====================================
  // MOSTRAR / OCULTAR CONTRASEÑAS
  // =====================================

  togglePassword(): void {
    this.mostrarPassword = !this.mostrarPassword;
  }

  toggleConfirmPassword(): void {
    this.mostrarConfirmPassword = !this.mostrarConfirmPassword;
  }

  // =====================================
  // REGISTRAR USUARIO
  // =====================================

  registrar(): void {

    this.registerForm.markAllAsTouched();

    if (this.registerForm.invalid || this.enviando) {
      return;
    }

    this.enviando = true;

    // Preparar datos para enviar a la API
    const usuario = {
      nombreUsuario: this.f['nombreUsuario'].value.trim(),
      correo: this.f['correo'].value.trim(),
      password: this.f['password'].value
    };

    // Consumir servicio de registro
    this.usuarioService.registrar(usuario).subscribe({

      next: (respuesta) => {

        this.enviando = false;

        Swal.fire({
          icon: 'success',
          title: '¡Cuenta creada!',
          text: respuesta.mensaje ||
            'Tu cuenta ha sido registrada correctamente.',
          confirmButtonText: 'Iniciar sesión',
          confirmButtonColor: '#007F89',
          allowOutsideClick: false
        }).then(() => {

          this.router.navigate(['/login']);

        });

      },

      error: (error) => {

        this.enviando = false;

        const mensaje =
          error.error?.mensaje ||
          error.error?.message ||
          'No fue posible completar el registro. Inténtalo nuevamente.';

        Swal.fire({
          icon: 'error',
          title: 'Error al registrar',
          text: mensaje,
          confirmButtonText: 'Entendido',
          confirmButtonColor: '#007F89'
        });

      }

    });

  }

}
