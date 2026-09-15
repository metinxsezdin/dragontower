# Playworks spike: her kare yeniden kurulan tüp — 2026-09-15

Sahne `Spike.unity`: 300 birim × 2 halka × 11 vertex = 6611 vertex, 5 submesh, her kare `Mesh.Clear` + `SetVertices/SetNormals/SetUVs/SetTriangles`.
Oyunda görünür gövde ≈ 143 birim (≈ 3150 vertex), 10 submesh; spike daha ağır.

| Ölçüm | Sonuç | Not |
|---|---|---|
| Build hatasız bitti | pending — requires Editor GUI (user) | hata kodu varsa |
| Tüp dış yüzüyle, 5 renk bantlı görünüyor (submesh malzemeleri doğru) | pending — requires Editor GUI (user) | |
| Bantlar akıcı kayıyor (her kare güncelleme export'ta çalışıyor) | pending — requires Editor GUI (user) | |
| Tarayıcı konsolu temiz | pending — requires Editor GUI (user) | ilk hata satırı |
| Masaüstü FPS / build ms | pending — requires Editor GUI (user) | |
| CPU 4× yavaşlatmada FPS / build ms | pending — requires Editor GUI (user) | |
| Telefon (model) FPS / build ms | pending — requires Editor GUI (user) | |
| Develop build boyutu | pending — requires Editor GUI (user) | KB |

## Karar
- Telefon FPS ≥ 50 ve build ≤ 4 ms → A yolu (her kare CPU tüp) onaylandı, Task 3'e geç.
- Değilse → DUR, kullanıcıya bildir. Yedek yol (sabit düz tüp mesh + helisi vertex shader'da bükme, renk için birim başına 1D doku) ayrı bir plan ister.

## Son export — Dragon Tower

| Ölçüm | Değer |
|---|---|
| Smoke: süre / dokunuş / H aralığı / tüp vertex / renderer / üçgen / malzeme / kapak px | durum=Lost süre=14,3 dokunuş=15 H=1,5..140,1 tüp vertex=3157 renderer=88 üçgen=9104 malzeme=35 kapak px=102; FAIL: "20 sn dolmadan tur bitti (Lost): denge ayarı gerekebilir" — bütçe ölçümleri (vertex/üçgen/malzeme/kapak px) hepsi geçti, yalnızca tur süresi 20 sn'yi doldurmadan bitti (denge sinyali, `ClimbConfig` değiştirilmedi; kullanıcıya bildirildi) |
| Develop build çalışıyor (tutorial, sarım, uçan iplik, parıltı, ipucu, tıkanma, tepe yenilgisi + tekrar, zafer, CTA) | pending — requires Editor GUI (user) |
| Konsol hataları | pending — requires Editor GUI (user) |
| Gerçek zamanlı gölge export'ta | pending — requires Editor GUI (user) |
| Telefon (model) FPS | pending — requires Editor GUI (user) |
| Ağ | pending — requires Editor GUI (user) |
| Playable dosya boyutu | pending — requires Editor GUI (user) — bütçe ≤ 5000 KB |
