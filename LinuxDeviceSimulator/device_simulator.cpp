#include <iostream>
#include <random>
#include <thread>
#include <chrono>
#include <cstring>
#include <arpa/inet.h>
#include <unistd.h>

using namespace std;

bool running = true;

void handleSignal(int sig){
    running = false;
}

//function to generate random float values
float generateRandom(float min, float max)
{
    static random_device rd;
    static mt19937 gen(rd());
    uniform_real_distribution<float> dist(min, max);

    return dist(gen);
};

int main()
{
    int server_fd, new_socket;
    struct sockaddr_in address;
    int addrlen = sizeof(address);
    int opt = 1;
    const int PORT = 8080;

    // Create socket
    server_fd = socket(AF_INET, SOCK_STREAM, 0);
    if (server_fd < 0)
    {
        perror("Socket failed");
        return 1;
    }

    setsockopt(server_fd, SOL_SOCKET, SO_REUSEADDR, &opt,sizeof(opt));

    address.sin_family = AF_INET;
    address.sin_addr.s_addr = INADDR_ANY;
    address.sin_port = htons(PORT);

    // Bind
    auto bindValue = bind(server_fd, (struct sockaddr*)&address, addrlen);
    if (bindValue <0)
    {
        perror("Bind failed");
        return 1;
    }

    //Listen
    if (listen(server_fd,3) < 0)
    {
        perror("Listen failed");
        return 1;
    }
    
    cout << "Device Server started on port 8080..." << endl;

    //Accept client
    new_socket = accept(server_fd, (struct sockaddr*)&address,(socklen_t*)&addrlen);
    if(new_socket < 0)
    {
        perror("Accept failed");
        return 1;
    }

    cout << "Client connected" << endl;


    bool isMeasuring = false;
    char buffer[1024] = {0};
    while (running)
    {
        int valread = recv(new_socket, buffer, 1024, MSG_DONTWAIT);

        if (valread > 0)
        {
            string command(buffer, valread);

            if (command.find("START") != string::npos)
            {
                isMeasuring = true;
                cout << "Measurement Started..." << endl;
            }
            else if (command.find("STOP") != string::npos)
            {
                isMeasuring = false;
                cout << "Measurement Stopped..." << endl;
            }
        }

        if (isMeasuring)
        {
            float temperature = generateRandom(20.0, 30.0);
            float humidity = generateRandom(30.0, 70.0);
            float pressure = generateRandom(1000.0, 1025.0);

            string message = "{ \"temperature\": " + to_string(temperature) + ", \"humidity\": " + to_string(humidity) + ", \"pressure\": " + to_string(pressure) + "}\n";
            cout << message;
            send(new_socket, message.c_str(),message.size(),0);
        }
        this_thread::sleep_for(chrono::seconds(2));
    }

    close(new_socket);
    close(server_fd);
    
    return 0;
}


