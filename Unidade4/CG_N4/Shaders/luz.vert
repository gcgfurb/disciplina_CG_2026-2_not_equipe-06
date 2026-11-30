#version 330 core

layout(location = 0) in vec3 aPos;
layout(location = 1) in vec3 aNormal;
layout(location = 2) in vec2 aTexCoords;

out vec3 Normal;
out vec3 FragPos;
out vec2 TexCoords;

uniform mat4 model;
uniform mat4 view;
uniform mat4 projection;

// As matrizes chegam em convencao "linha" (vetor * matriz), a mesma do shader.vert.
void main(void)
{
    TexCoords = aTexCoords;
    gl_Position = vec4(aPos, 1.0) * model * view * projection;

    // posicao do fragmento e normal no espaco do mundo
    FragPos = vec3(vec4(aPos, 1.0) * model);
    Normal = aNormal * mat3(transpose(inverse(model)));
}
