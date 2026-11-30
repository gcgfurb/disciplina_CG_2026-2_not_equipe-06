#version 330 core
// Tecla [1]: 2-BasicLighting (ambiente + difusa + especular, uma luz pontual).
// A cor do objeto vem da textura.

out vec4 FragColor;

uniform sampler2D diffuseMap;
uniform vec3 lightColor;
uniform vec3 lightPos;
uniform vec3 viewPos;

in vec3 Normal;
in vec3 FragPos;
in vec2 TexCoords;

void main()
{
    vec3 objectColor = texture(diffuseMap, TexCoords).rgb;

    // ambiente
    float ambientStrength = 0.1;
    vec3 ambient = ambientStrength * lightColor;

    // difusa
    vec3 norm = normalize(Normal);
    vec3 lightDir = normalize(lightPos - FragPos);
    float diff = max(dot(norm, lightDir), 0.0);
    vec3 diffuse = diff * lightColor;

    // especular
    float specularStrength = 0.5;
    vec3 viewDir = normalize(viewPos - FragPos);
    vec3 reflectDir = reflect(-lightDir, norm);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), 32);
    vec3 specular = specularStrength * spec * lightColor;

    FragColor = vec4((ambient + diffuse + specular) * objectColor, 1.0);
}
