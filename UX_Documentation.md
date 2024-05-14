# UX Specific Documentation
- The objective is to have a series of buttons and add functionality to them
- This report aims to describe the functionality of the project as well as keep a log of the problems/bugs we have encountered.

## Background
- The FarmLens project needed an accessible interface to use the Machine Learning model that we trained. The UX designed through the Unity engine provides a simple yet high value solution to this problem.

## UX Design Strategy
- Currently: The middle button activates the snapshot feature
- This feature was chosen, as it is the simplest way to use the machine learning model to identify the ripe/unripe strawberries

## Current Progress
- The Machine Learning model is connected and able to identify and display the results onto the screen
- Current state of the project:
  - What aspects of the UX are implemented?
    - The UX currently has a single button working for the snapshot feature to be activated (04/15/2024)
  - How does it integrate with the overall project?
    - This is currently the only way to access the Learning Model from the user's experience. 
- ADD IMAGES HERE: Provide examples/screenshots to illustrate the progress.

## Challenges Encountered

- Discuss specific UX design challenges faced:
  - Technical hurdles within Unity.
    - We have had trouble with Unity in terms of compatibility
      - We have tried many different versions of Unity that work for either HoloLens1 or HoloLens2. We are still doing research on what may work on both platforms in order to have more versatility for our program.
    - Unity was a new platform and we did not know the following:
         - How the Unity Engine is organized/works
         - What we need in order to get the project set up
         - How to connect the Hololens devices to this engine
         - How to give functionality for the user to access
    - Issues with user interface design, interaction flow, etc.

- GitHub permissions not working with users
  - I faced constant problems with GitHub throughout the project. 
    - The first problem was accepting the invite and not having access to a repository.
    - The second problem I faced with GitHub was the inability to upload my files and project versions to the repository. My computer was not allowed to push files onto the repository regardless of the permissions on my account.
  - Restrictions with available computational resources

## Solutions and Improvements
- A solution we had to use was sticking to the HoloLens2 versions of the project. This is because there is a higher probability that this version will be more useful going forward than the HoloLens1 version. 
- As far as strategy, we had a lot of changes to our strategy. First we thought we could integrate the model directly into the project. We found that this was not possible because it needed an agent. We made an API the middle man between the Unity UX and the Machine Learning model. For the live version and the live streaming versions we wanted to use Unity as well. However, we were not able to overlap the results with the real-world through the hololens. For the live version we resorted to making a call to the API through a separate python project. 
- When using the python project for the live version of this project, we ran into a problem due to the lack of resources. Due to the hololens’s portable nature and low resources and the lack of funds to buy virtual/remote computational power we were not able to create a successful live version of the project. The only live version we have been able to deploy is very laggy and not very responsive. 

## Next Steps
- A next step is to invest more funds and improve the latency of the live version. 
- The improvement of the learning model would be helpful to improve this project. This is because it is still detecting non-strawberry objects as well as other fruits.

## Conclusion
- The FarmLens project has been successfully implemented with limitations. 
- The creation of an application using the Unity engine and the MRTK3 packets for HoloLens was possible

## Unity Version Information

| Unity Version       | Description                                                                                                                        
|---------------------|-------------------------------------------------------------------------------------------------------------------------------------
| 2022.3.19f1         | This is the most stable version of Unity that we have found. It is limited to the HoloLens2 and accepts all the dependencies we used. 
| 2022.3.21f          | This version is good but faced some errors when using dependencies.                                                                  
| 2020.3.28f1         | This version was used to attempt a version where HoloLens 1 and 2 were functional. It did not go well.                               
| Any version before 2020 | We attempted to use various 2019 versions at the start of the project in order to make an application that both HoloLens devices could use. However, Unity versions before 2020 are not compatible with the Mixed Reality Tool Kit 3 (MRTK3). Additionally, versions from 2020 and forward are not longer supporting the HoloLens1 device. This is why it was impossible for us to create something compatible with both devices.

<br>
<br>
<br>

## Set-up Guide
Video to be uploaded here
