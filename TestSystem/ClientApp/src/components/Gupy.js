import React, { Component } from 'react';

export class Gupy extends Component {
    constructor(props) {
        super(props);
        this.state = {
            token: 'xyzptq',
            change: false,
        }
    }

    handlerToken = ev => {
        this.setState({ token: ev.target.value, change: true  });
    }

    save = () => {
        this.setState({ change: false });
        const bodyDta = {
            token: this.state.token,
            tokenName: 'Gupy',
            companyId: parseInt(this.state.companyId),
        };


        fetch('/api/tokenkeeper/', {
            body: JSON.stringify(bodyDta),
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
        })
    }

    render() {
        return (
            <div>
                <h1>Gupy Setup</h1>

                <p>Insira o token da gerado na plataforma Gupy:</p>

                <label htmlFor='token'>Token: </label>
                <input type='text' name='token' onChange={this.handlerToken} value={this.state.token} />

                <br />
                <button disabled={!this.state.change} className="btn btn-primary" onClick={this.save}>Save</button>
            </div>
        );
    }
}
