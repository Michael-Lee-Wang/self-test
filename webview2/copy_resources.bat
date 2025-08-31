: call copy_resources.bat  $(ConfigurationName) $(PlatformName) $(ProjectDir) $(SolutionDir) $(TargetDir)
echo copy resources after build
set ConfigurationName=%1
set PlatformName=%2
set ProjectDir=%3
set SolutionDir=%4
set TargetDir=%5

rmdir /s/q %TargetDir%\app
mkdir %TargetDir%\app

xcopy /y/s/e %SolutionDir%\test_app2\dist  %TargetDir%\app


