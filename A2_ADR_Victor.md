# ADR-001: Usar JWT como estrategia de autenticación en HelpDesk RD

## Estado
Aceptado

## Contexto
HelpDesk RD es una aplicación con dos tipos de usuarios principales: Clientes y Agentes de soporte, cada uno con permisos distintos dentro del sistema. El frontend está desarrollado en JavaScript y consume una API separada, por lo que no comparten el mismo dominio ni ciclo de vida de sesión. Esto hace que el manejo de autenticación basado en cookies de sesión sea menos flexible en un entorno de API REST desacoplada. Además, el sistema requiere autenticación escalable para poder integrarse fácilmente con futuros servicios o posibles aplicaciones móviles.

## Decisión
Se decidió utilizar JSON Web Tokens (JWT) como mecanismo de autenticación para HelpDesk RD. El backend generará un token firmado al iniciar sesión, el cual será enviado al cliente y almacenado en el frontend (por ejemplo, en localStorage o memoria). Este token será enviado en cada petición a la API mediante el header Authorization: Bearer. En el backend se validará el token en middleware para autorizar o denegar el acceso a los recursos protegidos. En una implementación típica en .NET o Node.js se utiliza una librería de JWT para la generación y validación del token.

## Alternativas consideradas

### 1. Autenticación basada en sesiones (cookies)
Consiste en almacenar la sesión del usuario en el servidor y enviar una cookie al cliente para identificarlo en cada request. El servidor mantiene el estado de la sesión.

No se eligió porque introduce estado en el servidor (stateful), lo que complica la escalabilidad horizontal y no es ideal para una API consumida por un frontend separado en JavaScript. Además, las cookies pueden ser menos convenientes en escenarios cross-domain.

---

### 2. OAuth2 con proveedor externo (como Google o Auth0)
Permite delegar la autenticación a un proveedor externo que maneja el login y emite tokens de acceso.

No se eligió porque añade complejidad innecesaria para el alcance actual de HelpDesk RD. El sistema no requiere autenticación social ni integración con terceros en esta fase del proyecto.

---

## Consecuencias

### Ventajas
- Autenticación stateless, lo que facilita la escalabilidad del sistema.
- Ideal para arquitecturas desacopladas entre frontend (JavaScript) y backend API.
- Fácil integración con futuros servicios móviles o microservicios.
- Reduce la dependencia del servidor para manejo de sesiones.

### Limitaciones o deuda técnica
- El manejo de expiración y refresh tokens debe implementarse correctamente para evitar problemas de seguridad.
- Si el token es robado, puede ser usado hasta que expire si no se implementan medidas adicionales.
- El almacenamiento en localStorage puede ser vulnerable a ataques XSS si el frontend no está bien protegido.
- Requiere cuidado adicional en la gestión de seguridad (rotación de tokens, expiración corta, etc.).