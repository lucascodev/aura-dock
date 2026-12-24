# Opens the shell that the user chose in Linux, with our preparation when it is one that we know.
AURADOCK_SCRIPTS=$(cd "$(dirname "$0")" && pwd)
shell=$(getent passwd "$(id -un)" 2>/dev/null | cut -d: -f7)
[ -n "$shell" ] || shell=${SHELL:-/bin/sh}
export SHELL="$shell" AURADOCK_SCRIPTS COLORTERM=truecolor

case ${shell##*/} in
    bash) exec "$shell" --rcfile "$AURADOCK_SCRIPTS/bash.sh" -i ;;
    zsh)
        AURADOCK_ZDOTDIR=${ZDOTDIR:-$HOME}
        ZDOTDIR=$AURADOCK_SCRIPTS/zsh
        export AURADOCK_ZDOTDIR ZDOTDIR
        exec "$shell" -l
        ;;
    *) exec "$shell" -l ;;
esac
