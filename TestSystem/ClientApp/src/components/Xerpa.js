import React, { Component } from 'react';

export class Xerpa extends Component {
    state = {
        companyId:0,
        token: 'xyzptq',
        change:false,
    }

    handlerCompany = ev => {
        this.setState({ companyId: ev.target.value, change: true });
    }

    handlerToken = ev => {
        this.setState({ token: ev.target.value, change: true });
    }

    save = () => {
        this.setState({ change: false });
        const bodyDta = {
            token: this.state.token,
            tokenName: 'Xerpa',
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
                <h1>Xerpa Setup</h1>
                <p>Insira o token da gerado na plataforma Xerpa:</p>

                <label htmlFor='companyId'>Company Id: </label>
                <input type='number' name='companyId' onChange={this.handlerCompany} value={this.state.companyId} />
                <br />
                <label htmlFor='token'>Token: </label>
                <input type='text' name='token' onChange={this.handlerToken} value={this.state.token} />

                <br />
                <button disabled={!this.state.change} className="btn btn-primary" onClick={this.save}>Save</button>
            </div>
        );
    }
}
