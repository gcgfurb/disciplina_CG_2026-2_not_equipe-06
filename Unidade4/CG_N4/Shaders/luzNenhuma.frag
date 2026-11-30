#version 330 core
// Tecla [0]: sem iluminacao. So a textura.

out vec4 FragColor;

in vec2 TexCoords;

uniform sampler2D diffuseMap;

void main()
{
    FragColor = texture(diffuseMap, TexCoords);
}
