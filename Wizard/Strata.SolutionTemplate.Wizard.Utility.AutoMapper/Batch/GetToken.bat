@ECHO OFF
REM Show usage if the parameter is missing or starts with a "?"
IF NOT "%~1"=="" GOTO TOO_MANY_PARAMETERS

REM Extract public key
"%ProgramFiles(x86)%\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.6.2 Tools\x64\sn.exe" -p ..\UtilityAutoMapperWizardStrongNameKey.snk outfile.key > NUL

REM Extract public key token
"%ProgramFiles(x86)%\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.6.2 Tools\x64\sn.exe" -t outfile.key > public-key-token.txt

REM Output the third line which has the token in it
FOR /F "tokens=* USEBACKQ" %%G IN (`MORE +3 public-key-token.txt`) DO (
  SET OUTPUT_LINE=%%G
)

REM Remove the text before the actual token
ECHO %OUTPUT_LINE:~20,16%

REM Clean up
DEL public-key-token.txt
DEL outfile.key

GOTO DONE

:TOO_MANY_PARAMETERS

ECHO Too many parameters.  There are no parameters needed.
ECHO.

:USAGE
ECHO This batch file was created to use the original name of the strong name key. 
ECHO If there's an error modify this file to point to your "sn.exe" file or update the name of the .snk file in this batch file.
ECHO.
ECHO.      GetToken.bat
ECHO.
ECHO This key is used in the .vstemplate file of the project template, in the WizardExtension, Assembly's PublicKeyToken property.
ECHO.

:DONE