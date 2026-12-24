# Tells Aura Dock where each prompt and command begins and ends. The files of the user are read first and never changed.
[ -r /etc/profile ] && . /etc/profile
if [ -r ~/.bash_profile ]; then . ~/.bash_profile
elif [ -r ~/.bash_login ]; then . ~/.bash_login
elif [ -r ~/.profile ]; then . ~/.profile
elif [ -r ~/.bashrc ]; then . ~/.bashrc
fi

__auradock_original=("${PROMPT_COMMAND[@]}")
__auradock_started=

__auradock_folder() {
    if [ -n "$MSYSTEM" ]; then printf '\e]9;9;%s\a' "$(pwd -W)"
    else printf '\e]7;file://%s%s\a' "$HOSTNAME" "$PWD"
    fi
}

__auradock_restore() { return "$1"; }

__auradock_prompt() {
    local code=$? command
    [ -n "$__auradock_started" ] && printf '\e]133;D;%s\a' "$code"
    __auradock_started=1
    for command in "${__auradock_original[@]}"; do
        __auradock_restore "$code"
        eval "$command"
    done
    __auradock_folder
    case $PS1 in
        *'133;A'*) ;;
        *) PS1='\[\e]133;A\a\]'$PS1'\[\e]133;B\a\]' ;;
    esac
}

PROMPT_COMMAND=__auradock_prompt
PS0='\e]133;C\a'$PS0
