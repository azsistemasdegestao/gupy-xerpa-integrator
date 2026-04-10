import React, { Component } from 'react';
import { Xerpa } from './Xerpa';
import { Gupy } from './Gupy';

export class Home extends Component {
    render() {
        return (
            <div className='setupPanel'>
                <Xerpa />
                <hr />
                <Gupy />
            </div>
        );
    }
}
