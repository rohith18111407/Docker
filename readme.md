## Docker 

## Additional Commands

### 1. List of running containers:

```
docker ps
```

![alt text](image-17.png)

![alt text](image-18.png)

### 2. To get absolutely all containers

```
docker ps -a
```

![alt text](image-19.png)


### 3. Stop a particular container 

use name or id, can use first three digits of container id

```
docker stop c94
```

![alt text](image-21.png)

![alt text](image-22.png)

### 4. To get rid of all inactive containers

```
docker container prune
```

![alt text](image-23.png)


![alt text](image-24.png)

### 5. To remove a specific container

![alt text](image-25.png)

- Use id or name to remove a container
- use --force to remove a running container

```
docker rm 3de
docker rm 3de --force
```

![alt text](image-26.png)

![alt text](image-27.png)

### 6. To remove a specific image

![alt text](image-28.png)

- Use id or name to remove an image
- Always delete the container and then remove its image

```
docker rmi 53ff
```

![alt text](image-29.png)

![alt text](image-30.png)




## 1-hello-docker

### hello.js

```
console.log('Hello Docker!');
```

### Dockerfile

```
# select the base image to run the app. We want to run a javascript app, so we use the node runtime image from docker hub
# we can use any image from docker hub. We can also use a custom image that we have created
# node:20-alpine -> node is the image name, 20-alpine is the tag
# alpine is a lightweight version of linux
# we can see complete list of node image tags here: https://hub.docker.com/_/node
FROM node:20-alpine

# set the working directory to /app. This is the directory where the commands will be run. We can use any directory name but /app is a standard convention
WORKDIR /app

# copy everything from the current directory to the PWD (Present Working Directory) inside the container. 
# First `.` is the path to the current directory on the host machine. Second `.` is the path to the current directory inside the container i.e., source and destination
# source - current directory on the host machine
# destination - current directory inside the container (/app)
COPY . .

# commands to run the app
CMD node hello.js

# build the image
# docker build -t hello-docker .
    # -t -> tag the image with a name
    # hello-docker -> name of the image
    # . -> path to the Dockerfile
```

### Terminal

```
docker build -t hello-docker .
```

![alt text](image.png)

![alt text](image-1.png)

```
docker images
```

![alt text](image-2.png)

### Run or Containerize the docker image

```
docker run hello-docker
```

![alt text](image-3.png)


![alt text](image-4.png)


### Click on the container name

![alt text](image-5.png)

### To open up the application in shell mode

```
docker run -it hello-docker sh
```

-it = interactive mode

![alt text](image-6.png)

```
node hello.js
```

![alt text](image-7.png)

![alt text](image-8.png)

### Click on the container name

![alt text](image-9.png)

![alt text](image-10.png)


```
exit
```

![alt text](image-11.png)


## react-docker

### React Application

```
npm create vite@latest react-docker
```

Select framework : react
Select variant : Typescript

![alt text](image-12.png)


### Dockerfile

```
# set the base image to create the image for react app
FROM node:20-alpine

# create a user with permissions to run the app
# -S -> create a system user
# -G -> add the user to a group
# This is done to avoid running the app as root
# If the app is run as root, any vulnerability in the app can be exploited to gain access to the host system
# It's a good practice to run the app as a non-root user
RUN addgroup app && adduser -S -G app app

# set the user to run the app
USER app

# set the working directory to /app
WORKDIR /app

# copy package.json and package-lock.json to the working directory
# This is done before copying the rest of the files to take advantage of Docker’s cache
# If the package.json and package-lock.json files haven’t changed, Docker will use the cached dependencies
COPY package*.json ./

# sometimes the ownership of the files in the working directory is changed to root
# and thus the app can't access the files and throws an error -> EACCES: permission denied
# to avoid this, change the ownership of the files to the root user
USER root

# change the ownership of the /app directory to the app user
# chown -R <user>:<group> <directory>
# chown command changes the user and/or group ownership of for given file.
RUN chown -R app:app .

# change the user back to the app user
USER app

# install dependencies
RUN npm install

# copy the rest of the files to the working directory
COPY . .

# expose port 5173 to tell Docker that the container listens on the specified network ports at runtime
EXPOSE 5173

# command to run the app
CMD npm run dev
```

### .dockerignore

```
node_modules/
```

### terminal

```
docker build -t react-docker .
```

![alt text](image-13.png)

![alt text](image-14.png)

```
docker run react-docker
```

![alt text](image-15.png)

![alt text](image-16.png)


Note: 
- Expose inform docker that the container should listen to that particular expose port during the runtime.
- Docker and its container knows the expose port on which it should listen but the host doesn't know these.
- Default, containers run in the isolated environment and they do not expose the port to the host machine (Main Computer that is running the application)
- Port is not accessible outside of the container.
- Port Mapping is a concept in Docker that allows to map ports between the docker container and the host machine

### Modify package.json

```
{
  "name": "react-docker",
  "private": true,
  "version": "0.0.0",
  "type": "module",
  "scripts": {
    "dev": "vite",
    "build": "tsc -b && vite build",
    "lint": "eslint .",
    "preview": "vite preview"
  },
  "dependencies": {
    "react": "^19.1.0",
    "react-dom": "^19.1.0"
  },
  "devDependencies": {
    "@eslint/js": "^9.29.0",
    "@types/react": "^19.1.8",
    "@types/react-dom": "^19.1.6",
    "@vitejs/plugin-react": "^4.5.2",
    "eslint": "^9.29.0",
    "eslint-plugin-react-hooks": "^5.2.0",
    "eslint-plugin-react-refresh": "^0.4.20",
    "globals": "^16.2.0",
    "typescript": "~5.8.3",
    "typescript-eslint": "^8.34.1",
    "vite": "^7.0.0"
  }
}
```

### to package.json

```
{
  "name": "react-docker",
  "private": true,
  "version": "0.0.0",
  "type": "module",
  "scripts": {
    "dev": "vite --host",
    "build": "tsc -b && vite build",
    "lint": "eslint .",
    "preview": "vite preview"
  },
  "dependencies": {
    "react": "^19.1.0",
    "react-dom": "^19.1.0"
  },
  "devDependencies": {
    "@eslint/js": "^9.29.0",
    "@types/react": "^19.1.8",
    "@types/react-dom": "^19.1.6",
    "@vitejs/plugin-react": "^4.5.2",
    "eslint": "^9.29.0",
    "eslint-plugin-react-hooks": "^5.2.0",
    "eslint-plugin-react-refresh": "^0.4.20",
    "globals": "^16.2.0",
    "typescript": "~5.8.3",
    "typescript-eslint": "^8.34.1",
    "vite": "^7.0.0"
  }
}
```

### terminal

```
docker build -t react-docker .
```

![alt text](image-32.png)

![alt text](image-31.png)


```
docker run -p 5173:5173 react-docker
```

![alt text](image-33.png)

![alt text](image-34.png)

Visit : 

http://localhost:5173/

![alt text](image-35.png)

### Try modiying the code in App.tsx from

```
import { useState } from 'react'
import reactLogo from './assets/react.svg'
import viteLogo from '/vite.svg'
import './App.css'

function App() {
  const [count, setCount] = useState(0)

  return (
    <>
      <div>
        <a href="https://vite.dev" target="_blank">
          <img src={viteLogo} className="logo" alt="Vite logo" />
        </a>
        <a href="https://react.dev" target="_blank">
          <img src={reactLogo} className="logo react" alt="React logo" />
        </a>
      </div>
      <h1>Vite + React</h1>
      <div className="card">
        <button onClick={() => setCount((count) => count + 1)}>
          count is {count}
        </button>
        <p>
          Edit <code>src/App.tsx</code> and save to test HMR
        </p>
      </div>
      <p className="read-the-docs">
        Click on the Vite and React logos to learn more
      </p>
    </>
  )
}

export default App
```

### to App.tsx

```
import { useState } from 'react'
import reactLogo from './assets/react.svg'
import viteLogo from '/vite.svg'
import './App.css'

function App() {
  const [count, setCount] = useState(0)

  return (
    <>
      <div>
        <a href="https://vite.dev" target="_blank">
          <img src={viteLogo} className="logo" alt="Vite logo" />
        </a>
        <a href="https://react.dev" target="_blank">
          <img src={reactLogo} className="logo react" alt="React logo" />
        </a>
      </div>
      <h1>Docker is awesome</h1>
      <div className="card">
        <button onClick={() => setCount((count) => count + 1)}>
          count is {count}
        </button>
        <p>
          Edit <code>src/App.tsx</code> and save to test HMR
        </p>
      </div>
      <p className="read-the-docs">
        Click on the Vite and React logos to learn more
      </p>
    </>
  )
}

export default App
```

![alt text](image-36.png)


- No change in output, Hence stop the container and execute the following in terminal.

```
docker run -p 5173:5173 -v "$(pwd):/app" -v /app/node_modules react-docker
```

![alt text](image-37.png)

- Tell docker to mount the current working directory where we run the docker run command into the app directory inside the container.
- This means the local code is linked to the container where any changes in the local code is immediately reflected in the running container.
- pwd represents the current working directory, it executes in runtime to provide the current working directory.
- v stands for volume, we create a volume to keep track of any changes.
- the second v stands for creating a new volume for the node modules directory within the container, we do this to ensure the volume mount is vailable in the container.
- Now when the container is executed, it makes use of the existing node_modules from the named volume and any change to dependencies won't require a reinstall when starting the container
 
![alt text](image-38.png)

### Change App.tsx to

```
import { useState } from 'react'
import reactLogo from './assets/react.svg'
import viteLogo from '/vite.svg'
import './App.css'

function App() {
  const [count, setCount] = useState(0)

  return (
    <>
      <div>
        <a href="https://vite.dev" target="_blank">
          <img src={viteLogo} className="logo" alt="Vite logo" />
        </a>
        <a href="https://react.dev" target="_blank">
          <img src={reactLogo} className="logo react" alt="React logo" />
        </a>
      </div>
      <h1>Docker is awesome and interesting to learn</h1>
      <div className="card">
        <button onClick={() => setCount((count) => count + 1)}>
          count is {count}
        </button>
        <p>
          Edit <code>src/App.tsx</code> and save to test HMR
        </p>
      </div>
      <p className="read-the-docs">
        Click on the Vite and React logos to learn more
      </p>
    </>
  )
}

export default App
```

![alt text](image-39.png)

![alt text](image-40.png)

![alt text](image-41.png)

![alt text](image-42.png)

![alt text](image-43.png)


### Publish the docker image

```
docker login
```

![alt text](image-44.png)

### Push the react-docker image in Docker Hub

```
docker tag react-docker rohith18111407/react-docker
docker push rohith18111407/react-docker 
```

![alt text](image-45.png)

![alt text](image-46.png)

![alt text](image-47.png)

Visit:

docker.hub.com

![alt text](image-48.png)

- Now the image is available in DOcker Hub and other people can run this image and containerize the application

## vite-project

```
npm create vite@latest vite-project
```

![alt text](image-49.png)


### In terminal, to generate yaml file

```
docker init
```

![alt text](image-50.png)

Now it creates the files as mentioned in the terminal

### Modify the Dockerfile as below

```
# set the base image to create the image for react app
FROM node:20-alpine

# create a user with permissions to run the app
# -S -> create a system user
# -G -> add the user to a group
# This is done to avoid running the app as root
# If the app is run as root, any vulnerability in the app can be exploited to gain access to the host system
# It's a good practice to run the app as a non-root user
RUN addgroup app && adduser -S -G app app

# set the user to run the app
USER app

# set the working directory to /app
WORKDIR /app

# copy package.json and package-lock.json to the working directory
# This is done before copying the rest of the files to take advantage of Docker’s cache
# If the package.json and package-lock.json files haven’t changed, Docker will use the cached dependencies
COPY package*.json ./

# sometimes the ownership of the files in the working directory is changed to root
# and thus the app can't access the files and throws an error -> EACCES: permission denied
# to avoid this, change the ownership of the files to the root user
USER root

# change the ownership of the /app directory to the app user
# chown -R <user>:<group> <directory>
# chown command changes the user and/or group ownership of for given file.
RUN chown -R app:app .

# change the user back to the app user
USER app

# install dependencies
RUN npm install

# copy the rest of the files to the working directory
COPY . .

# expose port 5173 to tell Docker that the container listens on the specified network ports at runtime
EXPOSE 5173

# command to run the app
CMD npm run dev
```

### Modify the compose.yaml as below

```
services:
  web:
    build:
      context: .
    ports:
      - 5173:5173
    volumes:
      - .:/app
      - /app/node_modules
```

### Modify package.json

```
{
  "name": "vite-project",
  "private": true,
  "version": "0.0.0",
  "type": "module",
  "scripts": {
    "dev": "vite --host",
    "build": "tsc -b && vite build",
    "lint": "eslint .",
    "preview": "vite preview"
  },
  "dependencies": {
    "react": "^19.1.0",
    "react-dom": "^19.1.0"
  },
  "devDependencies": {
    "@eslint/js": "^9.29.0",
    "@types/react": "^19.1.8",
    "@types/react-dom": "^19.1.6",
    "@vitejs/plugin-react": "^4.5.2",
    "eslint": "^9.29.0",
    "eslint-plugin-react-hooks": "^5.2.0",
    "eslint-plugin-react-refresh": "^0.4.20",
    "globals": "^16.2.0",
    "typescript": "~5.8.3",
    "typescript-eslint": "^8.34.1",
    "vite": "^7.0.0"
  }
}
```

### terminal

```
sudo docker compose up
```

![alt text](image-51.png)

Visit:

http://localhost:5173/


![alt text](image-52.png)


## Docker compose Watch 

- Listens to the changes
- Rebuilding the app
- Rerunning the container
- Automatically updates the service containers while working
-  1. Sync - operation moves changed files from the local computer to the right places in the container making sure that everything stays up to date in real-time.
- 2. Rebuild - process starts with the creation of new container images and then it updates the services, this is beneficial when rolling out the changes to the applications in production guaranteeing the most recent version of the code is in operation.
- 3. Sync-Restart - Merges the sync and rebuild processes , it begins by syncing modifications from the host file system to the container paths and then estarting the container, this is beneficial when developing and testing of the applications ensuring the most recent code version is active with immediate reflection of changes in the running application.

## mern-docker

### frontend/Dockerfile

```
FROM node:20-alpine
# RUN addgroup app && adduser -S -G app app
# USER app
WORKDIR /app
COPY package*.json ./
# USER root
# RUN chown -R app:app .
# USER app
RUN npm install
COPY . .
EXPOSE 5173
CMD npm run dev
```

### frontend/.dockerignore

```
node_modules
```

### backend/Dockerfile

```
FROM node:20-alpine3.18

RUN addgroup app && adduser -S -G app app

USER app

WORKDIR /app

COPY package*.json ./

# change ownership of the /app directory to the app user
USER root

# change ownership of the /app directory to the app user
# chown -R <user>:<group> <directory>
# chown command changes the user and/or group ownership of for given file.
RUN chown -R app:app .

# change the user back to the app user
USER app

RUN npm install

COPY . . 

EXPOSE 8000 

CMD npm start
```

### backend/.dockerignore

```
node_modules
```

### compose.yaml

```
# specify the version of docker-compose
version: "3.8"

# define the services/containers to be run
services:
  # define the frontend service
  # we can use any name for the service. A standard naming convention is to use "web" for the frontend
  web:
    # we use depends_on to specify that service depends on another service
    # in this case, we specify that the web depends on the api service
    # this means that the api service will be started before the web service
    depends_on: 
      - api
    # specify the build context for the web service
    # this is the directory where the Dockerfile for the web service is located
    build: ./frontend
    # specify the ports to expose for the web service
    # the first number is the port on the host machine
    # the second number is the port inside the container
    ports:
      - 5173:5173
    # specify the environment variables for the web service
    # these environment variables will be available inside the container
    environment:
      VITE_API_URL: http://localhost:8000

    # this is for docker compose watch mode
    # anything mentioned under develop will be watched for changes by docker compose watch and it will perform the action mentioned
    develop:
      # we specify the files to watch for changes
      watch:
        # it'll watch for changes in package.json and package-lock.json and rebuild the container if there are any changes
        - path: ./frontend/package.json
          action: rebuild
        - path: ./frontend/package-lock.json
          action: rebuild
        # it'll watch for changes in the frontend directory and sync the changes with the container real time
        - path: ./frontend
          target: /app
          action: sync

  # define the api service/container
  api: 
    # api service depends on the db service so the db service will be started before the api service
    depends_on: 
      - db

    # specify the build context for the api service
    build: ./backend
    
    # specify the ports to expose for the api service
    # the first number is the port on the host machine
    # the second number is the port inside the container
    ports: 
      - 8000:8000

    # specify environment variables for the api service
    # for demo purposes, we're using a local mongodb instance
    environment: 
      DB_URL: mongodb://db/anime
    
    # establish docker compose watch mode for the api service
    develop:
      # specify the files to watch for changes
      watch:
        # it'll watch for changes in package.json and package-lock.json and rebuild the container and image if there are any changes
        - path: ./backend/package.json
          action: rebuild
        - path: ./backend/package-lock.json
          action: rebuild
        
        # it'll watch for changes in the backend directory and sync the changes with the container real time
        - path: ./backend
          target: /app
          action: sync

  # define the db service
  db:
    # specify the image to use for the db service from docker hub. If we have a custom image, we can specify that in this format
    # In the above two services, we're using the build context to build the image for the service from the Dockerfile so we specify the image as "build: ./frontend" or "build: ./backend".
    # but for the db service, we're using the image from docker hub so we specify the image as "image: mongo:latest"
    # you can find the image name and tag for mongodb from docker hub here: https://hub.docker.com/_/mongo
    image: mongo:latest

    # specify the ports to expose for the db service
    # generally, we do this in api service using mongodb atlas. But for demo purposes, we're using a local mongodb instance
    # usually, mongodb runs on port 27017. So we're exposing the port 27017 on the host machine and mapping it to the port 27017 inside the container
    ports:
      - 27017:27017

    # specify the volumes to mount for the db service
    # we're mounting the volume named "anime" inside the container at /data/db directory
    # this is done so that the data inside the mongodb container is persisted even if the container is stopped
    volumes:
      - anime:/data/db

# define the volumes to be used by the services
volumes:
  anime:
```

### terminal

```
sudo docker compose up
```

![alt text](image-53.png)

![alt text](image-54.png)

![alt text](image-55.png)

![alt text](image-56.png)


Visit

http://localhost:5173/

![alt text](image-57.png)

- Click on Share, Enter details, Even after refreshing the page, the content persists

![alt text](image-58.png)

- Now modify the changes in code to check for any updates in the output

### Modify from frontend/src/App.jsx 

```
import { BrowserRouter as Router, Route, Routes, Link } from "react-router-dom";

import Home from "./pages/Home";
import Create from "./pages/Create";

import "./App.css";

function App() {
  return (
    <Router>
      <nav className="navbar">
        <Link to="/" className="navbar_title">
          <h1>Anime</h1>
        </Link>
        <div className="navbar_links">
          <Link to="/" className="navbar_link">
            Home
          </Link>
          <Link to="/create" className="navbar_link">
            Share
          </Link>
        </div>
      </nav>

      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/create" element={<Create />} />
      </Routes>
    </Router>
  );
}

export default App;
```

### to frontend/src/App.jsx

```
import { BrowserRouter as Router, Route, Routes, Link } from "react-router-dom";

import Home from "./pages/Home";
import Create from "./pages/Create";

import "./App.css";

function App() {
  return (
    <Router>
      <nav className="navbar">
        <Link to="/" className="navbar_title">
          <h1>Anime</h1>
        </Link>
        <div className="navbar_links">
          <Link to="/" className="navbar_link">
            Home
          </Link>
          <Link to="/create" className="navbar_link">
            Share
          </Link>
          <Link to="/create" className="navbar_link">
            Popular
          </Link>
        </div>
      </nav>

      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/create" element={<Create />} />
      </Routes>
    </Router>
  );
}

export default App;
```

Now visit 

http://localhost:5173/

No change in output

![alt text](image-58.png)

```
sudo docker compose watch
```

![alt text](image-59.png)


Now visit 

http://localhost:5173/

![alt text](image-60.png)

![alt text](image-61.png)

Now lets check backend

```
npm install colors
```

![alt text](image-62.png)

![alt text](image-63.png)

## next-docker

```
docker init
```

![alt text](image-64.png)

### Dockerfile

```
# inherit from a existing image to add the functionality
FROM node:20-alpine3.18

# RUN addgroup app && adduser -S -G app app
# USER app

# Set the working directory and assign ownership to the non-root user
WORKDIR /app

# Copy the package.json and package-lock.json files into the image.
COPY package*.json ./

# Install the dependencies.
RUN npm install

# Copy the rest of the source files into the image.
COPY . .

# Expose the port that the application listens on.
EXPOSE 3000

# Run the application.
CMD npm run dev
```


### compose.yaml

```
version: '3.8'

services:
  frontend:
    # uncomment the following line if you want to run a local instance of MongoDB
    # depends_on:
    #   - db
    build:
      context: .
      dockerfile: Dockerfile
    
    # do port mapping so that we can access the app from the browser
    ports:
      - 3000:3000
    
    # use docker compose to watch for changes and rebuild the container
    develop:
      watch:
        - path: ./package.json
          action: rebuild
        - path: ./next.config.js
          action: rebuild
        - path: ./package-lock.json
          action: rebuild
        - path: .
          target: /app
          action: sync
    
    # define the environment variables
    environment:
      # we're using MongoDB atlas so we need to pass in the connection string
      DB_URL: mongodb+srv://sujata:rnZzJjIDr3bIDymV@cluster0.hnn88vs.mongodb.net/ 

  # we're using MongoDB atlas so we don't need to run a local instance of MongoDB
  # but if you want to run a local instance, you can do it this way
  # db:
  #   image: mongo
  #   ports:
  #     - 27017:27017
  #   environment:
  #     - MONGO_INITDB_ROOT_USERNAME=sujata
  #     - MONGO_INITDB_ROOT_PASSWORD=rnZzJjIDr3bIDymV
  #   volumes:
  #     - tasked:/data/db
    
volumes:
  tasked:
```

### terminal

```
sudo docker compose up
```

![alt text](image-65.png)


![alt text](image-66.png)

![alt text](image-67.png)

Visit:

http://localhost:3000/

![alt text](image-68.png)

### Modify from app/page.tsx

```
import Link from "next/link";
import { getTasks } from "@/lib/action";

async function Home() {
  const allTasks = await getTasks();

  if (!allTasks) {
    return (
      <main className="p-8 bg-gray-100 min-h-screen">
        <section className="max-w-7xl mx-auto">
          <h1 className="text-4xl font-bold mb-6">Registred Tasks</h1>
          <div className="text-gray-600 text-left w-full">
            <p>No tasks found.</p>
          </div>
        </section>
      </main>
    );
  }

  return (
    <main className="p-8 bg-gray-100 min-h-screen">
      <section className="max-w-7xl mx-auto">
        <div className="flex justify-between items-center">
          <h1 className="text-4xl font-bold mb-6">Registred Tasks</h1>
          <Link href="/create" className="bg-blue-500 hover:bg-blue-700 text-white font-bold py-2 px-4 rounded">
            Create Task
          </Link>
        </div>
      
        <div className="grid grid-cols-1 gap-6 mt-5">
          {allTasks?.length > 0 &&
            allTasks.map((task) => (
              <div
                key={task._id}
                className="border text-card-foreground bg-white shadow-lg rounded-lg p-2"
                data-v0-t="card"
              >
                <div className="flex flex-col space-y-1.5 p-6">
                  <h3 className="text-2xl font-semibold leading-none tracking-tight">
                    {task.title}
                  </h3>
                  <p className="text-sm text-muted-foreground">
                    {task.description}
                  </p>
                </div>
                <div className="items-center flex justify-end px-6 pb-6">
                  <span className="inline-block bg-green-200 rounded-full px-3 py-1 text-sm font-semibold text-green-700">
                    {task.status}
                  </span>
                </div>
              </div>
            ))}
        </div>
      </section>
    </main>
  );
}

export default Home;
```

### to app/page.tsx

```
import Link from "next/link";
import { getTasks } from "@/lib/action";

async function Home() {
  const allTasks = await getTasks();

  if (!allTasks) {
    return (
      <main className="p-8 bg-gray-100 min-h-screen">
        <section className="max-w-7xl mx-auto">
          <h1 className="text-4xl font-bold mb-6">Registered Tasks</h1>
          <div className="text-gray-600 text-left w-full">
            <p>No tasks found.</p>
          </div>
        </section>
      </main>
    );
  }

  return (
    <main className="p-8 bg-gray-100 min-h-screen">
      <section className="max-w-7xl mx-auto">
        <div className="flex justify-between items-center">
          <h1 className="text-4xl font-bold mb-6">Registered Tasks</h1>
          <Link href="/create" className="bg-blue-500 hover:bg-blue-700 text-white font-bold py-2 px-4 rounded">
            Create Task
          </Link>
        </div>
      
        <div className="grid grid-cols-1 gap-6 mt-5">
          {allTasks?.length > 0 &&
            allTasks.map((task) => (
              <div
                key={task._id}
                className="border text-card-foreground bg-white shadow-lg rounded-lg p-2"
                data-v0-t="card"
              >
                <div className="flex flex-col space-y-1.5 p-6">
                  <h3 className="text-2xl font-semibold leading-none tracking-tight">
                    {task.title}
                  </h3>
                  <p className="text-sm text-muted-foreground">
                    {task.description}
                  </p>
                </div>
                <div className="items-center flex justify-end px-6 pb-6">
                  <span className="inline-block bg-green-200 rounded-full px-3 py-1 text-sm font-semibold text-green-700">
                    {task.status}
                  </span>
                </div>
              </div>
            ))}
        </div>
      </section>
    </main>
  );
}

export default Home;
```

![alt text](image-69.png)


No change in output


### In terminal

```
sudo docker compose watch
```

![alt text](image-70.png)

![alt text](image-71.png)


The changes now gets updated in output

## DemoWebApiApp

```
dotnet new webapi -n DemoWebApiApp
```

![alt text](image-72.png)


```
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

![alt text](image-73.png)


```
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```

![alt text](image-75.png)


### Models/Driver.cs

```
namespace DemoWebApiApp.Models
{
    public class Driver
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int DriverNumber { get; set; }
    }
}
```

### Data/ApiDbContext.cs

```
using DemoWebApiApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebApiApp.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options)
        {

        }
        
        public DbSet<Driver> Drives { get; set; }
    }
}
```

### program.cs

```
using DemoWebApiApp.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var conn = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApiDbContext>(options =>
    options.UseNpgsql(conn));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
```

### appsettings.json

```
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection" : ""
  }
}
```

### Controllers/DriversController.cs

```
using DemoWebApiApp.Data;
using DemoWebApiApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoWebApiApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DriversController : ControllerBase
    {
        private readonly ILogger<DriversController> _logger;
        private readonly ApiDbContext _context;

        public DriversController(ILogger<DriversController> logger, ApiDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpGet(Name = "GetAllDrivers")]
        public async Task<IActionResult> Get()
        {
            var driver = new Driver
            {
                DriverNumber = 44,
                Name = "Michael Kong"
            };

            _context.Add(driver);
            await _context.SaveChangesAsync();

            var allDrivers = await _context.Drives.ToListAsync();

            return Ok(allDrivers);
        }
    }
}
```

### terminal

```
dotnet ef migrations add "initial-migrations"
```

![alt text](image-76.png)

![alt text](image-77.png)

### Dockerfile

```
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-env
WORKDIR /app

# Expose 80 for http and 443 for https
EXPOSE 80
EXPOSE 443

# Copy the csproj into the conatiner dir
COPY *.csproj ./
RUN dotnet restore

# Copy the rest of application into the conatiner
COPY . ./

# publish the application in release mode by creating a folder called out
RUN dotnet publish -c Release -o out

# Create a final build image
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS final-env
WORKDIR /app

COPY --from=build-env /app/out .

# Executes when the application starts
ENTRYPOINT ["dotnet","DemoWebApiApp.dll"]
```

### terminal

```
docker build -t demowebapiapp .
```

![alt text](image-80.png)

![alt text](image-81.png)

```
docker run -p 8081:80 -e ASPNETCORE_URLS=http://+:80 demowebapiapp
```

### docker-compose.yml

```
version : '3.4'

networks :
  dev:
    driver: bridge

services:
  demowebapi-app: 
    image: docker.io/library/demowebapi:latest 
    depends_on:
      - "app_db"
    container_name: demowebapiapp-services
    ports:
      - "8088:80"
    build:
      context: .
      dockerfile: Dockerfile
    environment:
      - ConnectionStrings__DefaultConnection=User ID=postgres;Password=ROHITH;Server=app_db;Port=5432;Database=SampleDbDriver;IntegratedSecurity=true;Pooling=true;
      - ASPNETCORE_URLS=http://+:80
    networks:
      - dev

  app_db:
    image: postgres:latest
    container_name: app_db
    environment:
      - POSTGRES_USER=postgres
      - POSTGRES_PASSWORD=ROHITH
      - POSTGRES_DB=SampleDbDriver
    ports:
      - "5433:5432"
    restart: always
    volumes: 
      - app_data:/var/lib/postgresql/data
    networks:
      - dev
  
volumes:
  app_data:
```

### terminal

```
docker-compose up
```

### appsettings.json

```
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection" : "User ID=postgres;Password=ROHITH;Server=localhost;Port=5433;Database=SampleDbDriver;IntegratedSecurity=true;Pooling=true;"
  }
}
```

### terminal

```
dotnet ef database update
```





