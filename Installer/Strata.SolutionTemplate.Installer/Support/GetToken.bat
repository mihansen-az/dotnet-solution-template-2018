@ECHO OFF
REM Show usage if the parameter is missing or starts with a "?"
IF NOT "%~2"=="" GOTO USAGE
IF "%~1"=="" GOTO USAGE
IF "%~1"=="?" GOTO USAGE

REM Extract public key
"%ProgramFiles(x86)%\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.6.2 Tools\x64\sn.exe" -p %1 outfile.key > NUL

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

:USAGE
ECHO Use strong name key filename as only parameter.  (If there's an error modify this file to point to your "sn.exe" file.)
ECHO.
ECHO.      GetToken.bat [Filename].snk
ECHO.

:DONE