# Tells Aura Dock where each prompt and command begins and ends. The files of the user are read first and never changed.
ZDOTDIR=$AURADOCK_ZDOTDIR
[ -r "$ZDOTDIR/.zshrc" ] && . "$ZDOTDIR/.zshrc"

__auradock_started=

__auradock_precmd() {
    local code=$?
    [ -n "$__auradock_started" ] && printf '\e]133;D;%s\a' "$code"
    __auradock_started=1
    printf '\e]7;file://%s%s\a' "$HOST" "$PWD"
    [[ $PS1 == *'133;A'* ]] || PS1=$'%{\e]133;A\a%}'$PS1$'%{\e]133;B\a%}'
}

__auradock_preexec() { printf '\e]133;C\a'; }

autoload -Uz add-zsh-hook
precmd_functions=(__auradock_precmd $precmd_functions)
add-zsh-hook preexec __auradock_preexec
