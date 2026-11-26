# FedeArroz 2026 — Handoff VR / NFC / Cardboard

> Documento para retomar el trabajo en otra sesión. Última actualización: **18/11/2026**.
> Proyecto Unity: `C:\Users\USER\Documents\Newrona\Repositories\FedeArroz 2026\U.Fedearroz2026`
> Unity **6000.3.27f1** · Build target activo: **Android**

---

## 1. Qué se hizo (estado actual)

### NFC
- `Assets/Scripts/ControlNFC.cs` — merge de nuestra versión + lo nuevo de la guía v16:
  - Input System (`Keyboard.onTextInput`), `contenidoPorDefecto`, `alPerderLectura`, `SimularFinDeLecturaNfc()`, `NfcService`.
  - Nuevo: `alCambiarEstado` (`UnityEvent<string>`), `IniciarReemplazo(int)`, `CancelarReemplazo()`, `ReemplazarTarjeta()`, persistencia en `PlayerPrefs`, `slotPendiente`.
  - `OnTagDetected` corregido para que el modo reemplazo funcione también desde Android.
- `Assets/Code/ScriptsNFC/NFCReaderAndroid.cs` — se conservó **nuestra** versión (NDEF + `NfcService`); **no** se adoptó la simplificada del paquete.
- GUID del script restaurado a `89aad7d36d03fcd4c84411d98534a903` (lo usan `Holobox.unity` y `NFC.unity`).

### Cardboard / VR
- Paquetes: `com.google.xr.cardboard@1.36.0` (tgz local en `Packages/`) + `com.unity.xr.management@4.5.4`.
- XR configurado en `Assets/XR/`: loader **Google Cardboard** en Android, `Initialize XR on Startup = OFF`.
- `Assets/Plugins/Android/mainTemplate.gradle` con appcompat, material, play-services-vision y **protobuf-javalite** + `useCustomMainGradleTemplate = true`.
- **minSdk = 26** (obligatorio para Cardboard; Android 8.0+).
- Escena nueva **`Assets/Level/Scenes/RuletaVR.unity`** (copia de HelloCardboard + integración NFC completa).
- `Assets/Scripts/CardboardStaticStartup.cs` — inicialización manual, **sin seguimiento de cabeza**, bloqueo horizontal.
- `TrackedPoseDriver` de la cámara **desactivado**, retícula desactivada.
- `Assets/Scripts/ReemplazoVR.cs` — lectura del gatillo por reflexión (no rompe si falta el plugin) + `Siguiente()` para botones.
- Muestra de Cardboard en `Assets/Samples/...` con asmdef que solo compila si el plugin está instalado (`CARDBOARD_XR_PRESENT`).
- **APK de prueba generado**: `Builds/RuletaVR.apk` (45 MB, 0 errores). **NO probado en dispositivo** (no había teléfono conectado).

### Pendiente inmediato
- [ ] Ejecutar el APK en el teléfono y validar los dos ojos + imagen estática.
- [ ] Decidir si se quita el ambiente de cubos (`CubeRoom`) de RuletaVR.
- [ ] Commit de todo lo de VR (nada de esto está commiteado).
- [ ] Volver a dejar `Holobox` como escena de build cuando se trabaje el holobox.

---

## 2. Antes de empezar cada sesión

```powershell
# 1) Ver qué editores Unity están abiertos (suele haber 2: FedeArroz y Colsubsidio)
unity status --format json

# 2) SIEMPRE pinear el proyecto en los comandos (evita AMBIGUOUS_EDITOR)
$P = "C:\Users\USER\Documents\Newrona\Repositories\FedeArroz 2026\U.Fedearroz2026"
unity status --until-ready --project-path $P --format json
```

> Hay otro editor abierto (Colsubsidio). Sin `--project-path` el CLI falla con `AMBIGUOUS_EDITOR`.

---

## 3. Cómo probar el VR en el teléfono

1. Conecta el teléfono por USB, activa **Depuración USB**, acepta la huella RSA.
2. Verifica que aparezca:
   ```powershell
   & "C:\Program Files\Unity\Hub\Editor\6000.3.27f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" devices
   ```
3. Instala (o deja que el agente lo haga):
   ```powershell
   adb install -r "C:\Users\USER\Documents\Newrona\Repositories\FedeArroz 2026\U.Fedearroz2026\Builds\RuletaVR.apk"
   ```
4. Log en vivo:
   ```powershell
   adb logcat -c
   adb logcat -s Unity
   ```
   Señales de éxito:
   ```
   [Cardboard] Perfil genérico Cardboard v2 guardado.
   [Cardboard] XR iniciado en modo estático (sin seguimiento de cabeza).
   [XR] [CardboardXrDisplayProvider]: Initializes Cardboard API.
   ```
5. Si hay crash, captura **completo** (no filtrado) y busca:
   ```powershell
   adb logcat -d > "$env:TEMP\log.txt"
   Select-String -Path "$env:TEMP\log.txt" -Pattern "Exception|Error|FATAL|Cardboard"
   ```

### Qué debo ver
- Pantalla dividida en dos ojos (estéreo).
- Imagen **quieta** al mover el teléfono.
- El video aparece en la pantalla flotante al acercar la tarjeta NFC.
- El texto de estado (`TxtEstadoVR`) cambia con el reemplazo de tarjetas.

---

## 4. Cómo recompilar

```powershell
$P = "C:\Users\USER\Documents\Newrona\Repositories\FedeArroz 2026\U.Fedearroz2026"

# Opción A: desde el editor abierto (rápido, asíncrono)
unity command build run --target Android --outputPath "Builds/RuletaVR.apk" --confirm true --project-path $P --format json
unity command build status --project-path $P --format json

# Opción B: CLI en batch (cierra/abre editor): útil si el editor está raro
unity build --target Android -o "Builds/RuletaVR.apk" $P
```

> La build usa la lista de escenas habilitadas en Build Settings.
> Para el VR debe estar **solo** `Assets/Level/Scenes/RuletaVR.unity` habilitada.
> Para el holobox debe estar **solo** `Assets/Level/Scenes/Holobox.unity`.

---

## 5. Prompts listos para copiar/pegar

### Para retomar
```
Retoma el proyecto FedeArroz (U.Fedearroz2026). Lee SIGUIENTE_SESION_VR_NFC.md,
revisa `unity status` y dime en 5 líneas el estado actual y qué falta.
```

### Para probar en el teléfono
```
Conecté el teléfono por USB. Instala Builds/RuletaVR.apk con adb, ábrelo y pásame
el logcat filtrado por Cardboard/Unity. Dime si arranca sin crash y si se ve el estéreo.
```

### Si la app se cierra al abrir
```
La app de RuletaVR se cierra al iniciar. Captura el logcat completo, busca
SIGABRT / NoClassDefFoundError / DeviceParamsUtils y dime la causa exacta antes de tocar nada.
```

### Si no hay estéreo o se ve un solo ojo
```
En RuletaVR no veo los dos ojos. Revisa en este orden: loader de Cardboard activo,
Initialize XR on Startup OFF, CardboardStaticStartup en CubeRoom y que no haya otro
XR loader conflictivo. No toques el TrackedPoseDriver (debe quedar desactivado).
```

### Para limpiar la escena
```
En Assets/Level/Scenes/RuletaVR.unity elimina el ambiente de muestra (CubeRoom, Point light,
Treasure, GraphicsAPIText) y deja solo: Player + Main Camera, Canvas World Space con
PantallaVideo y TxtEstadoVR, ControlNFC, NFCReaderAndroid, Video Players y ReemplazoVR.
Guarda la escena y compila de nuevo.
```

### Para volver al holobox
```
Deja la build lista para el holobox: solo Assets/Level/Scenes/Holobox.unity habilitada
en Build Settings, target Android, y confirma que compila sin errores.
```

### Para commitear
```
Haz commit de todo lo de VR/NFC con mensaje [feat] Cardboard VR estático + escena RuletaVR
y muéstrame el resumen de archivos.
```

### Para seguir con contenido (ruleta)
```
Vamos a montar la ruleta dentro de RuletaVR. Primero muéstrame el estado de la escena
y propón dónde va el contenido sin romper la pantalla de video ni el texto de estado.
```

---

## 6. Archivos y datos de referencia

| Cosa | Ruta / valor |
|---|---|
| Escena VR | `Assets/Level/Scenes/RuletaVR.unity` |
| Escena holobox | `Assets/Level/Scenes/Holobox.unity` |
| Escena NFC | `Assets/Level/Scenes/NFC.unity` |
| Script arranque VR | `Assets/Scripts/CardboardStaticStartup.cs` |
| Script reemplazo gatillo | `Assets/Scripts/ReemplazoVR.cs` |
| Control NFC | `Assets/Scripts/ControlNFC.cs` |
| Lector Android | `Assets/Code/ScriptsNFC/NFCReaderAndroid.cs` |
| Gradle custom | `Assets/Plugins/Android/mainTemplate.gradle` |
| Manifest Android | `Assets/Plugins/Android/AndroidManifest.xml` (ya tiene permiso NFC) |
| XR settings | `Assets/XR/` |
| Paquete Cardboard | `Packages/com.google.xr.cardboard-1.36.0.tgz` |
| Render Texture | `Assets/Contenido/PantallaRT.renderTexture` (1920×1080, sRGB) |
| Videos | `Assets/Contenido/1.webm`, `2.webm` (la guía recomienda `.mp4` H.264) |
| APK de prueba | `Builds/RuletaVR.apk` |
| App ID Android | `com.Newrona.Fedearroz2026` |
| minSdk | 26 (Android 8.0) |
| Active Input Handling | **New** (Input System) — no cambiar a "Old" |
| GUID ControlNFC | `89aad7d36d03fcd4c84411d98534a903` — **no cambiar** |

---

## 7. Problemas conocidos y su causa

| Síntoma | Causa | Solución |
|---|---|---|
| `Missing (Mono Script)` en Holobox/NFC | El paquete cambió el GUID de `ControlNFC.cs.meta` | Restaurar el GUID de la tabla de arriba |
| `AMBIGUOUS_EDITOR` | Hay 2 editores abiertos | Usar `--project-path $P` |
| `CS0246: 'Google' could not be found` | Falta el plugin Cardboard | Ya instalado; si reaparece, revisar `Packages/manifest.json` |
| `minSdkVersion 25 < 26` | Cardboard exige API 26 | `PlayerSettings.Android.minSdkVersion = 26` |
| `Theme.AppCompat.NoActionBar not found` | Falta appcompat en Gradle | `mainTemplate.gradle` + `useCustomMainGradleTemplate` |
| App cierra al iniciar (SIGABRT) | Falta `protobuf-javalite` | Ya está en `mainTemplate.gradle` |
| Cabeza no gira / gira cuando no debe | `TrackedPoseDriver` | **Desactivado a propósito** (modo estático) |
| Scripts del sample no compilan sin el plugin | asmdef con `defineConstraints` | Ya resuelto: `CARDBOARD_XR_PRESENT` |
| `MissingReferenceException: StateSetter` (B_Extension) | Bug del asset de jerarquía en el editor | Ignorar, no afecta al build |
| Warning DOTween "Infinite loops inside a Sequence" | Viene de Anima DG, no de nuestro código | Ignorar |

---

## 8. Checklist para la próxima sesión

- [ ] Abrir Unity del proyecto (`unity open $P`).
- [ ] Confirmar `unity status --until-ready` con `--project-path`.
- [ ] Instalar/probar `Builds/RuletaVR.apk` en el teléfono.
- [ ] Validar: dos ojos, imagen quieta, video al acercar tarjeta, texto de estado.
- [ ] Quitar el ambiente de muestra si ya no se necesita.
- [ ] Commit de VR/NFC.
- [ ] Definir contenido real de la ruleta.
- [ ] (Opcional) Crear Build Profile "Holobox" y "RuletaVR" para no tocar la lista de escenas.
