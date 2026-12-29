describe('Parents journey when not eligible', () => {

    it('Will return the correct responses if the Parent is not eligible for free school meals', () => {
        cy.completePrivateBetaSchoolCheck();
        cy.get('#FirstName').type('Tim');
        cy.get('#LastName').type('TESTER');
        cy.get('#DateOfBirth\\.Day').type('01');
        cy.get('#DateOfBirth\\.Month').type('01');
        cy.get('#DateOfBirth\\.Year').type('1990');
        cy.get('#IsNinoSelected').click();

        cy.get('#NationalInsuranceNumber').type('PN668767B');
        cy.contains('Save and continue').click();

        cy.url().should('include', '/Check/Loader');
        cy.get('.govuk-notification-banner__heading', { timeout: 60000 }).should('include.text', 'Your children may not be eligible for free school meals');
        cy.get('.govuk-notification-banner__title').should('include.text', 'May not be eligible');
    });

    it('Will return the correct response if we cannot find the user', () => {
        cy.completePrivateBetaSchoolCheck();
        cy.get('#FirstName').type('Tim');
        cy.get('#LastName').type('TESTER');
        cy.get('#DateOfBirth\\.Day').type('01');
        cy.get('#DateOfBirth\\.Month').type('01');
        cy.get('#DateOfBirth\\.Year').type('1990');
        cy.get('#IsNinoSelected').click();

        cy.get('#NationalInsuranceNumber').type('PN668767B');
        cy.contains('Save and continue').click();

        cy.url().should('include', '/Check/Loader');
        cy.get('.govuk-notification-banner__heading', { timeout: 60000 }).should('include.text', 'Your children may not be eligible for free school meals');
        cy.get('.govuk-notification-banner__title').should('include.text', 'May not be eligible');

    });

    it('Will return the correct error response if the user inputs a NI number in the incorrect format', () => {
        cy.completePrivateBetaSchoolCheck();
        cy.get('#FirstName').type('Tim');
        cy.get('#LastName').type('Smith');
        cy.get('#DateOfBirth\\.Day').type('01');
        cy.get('#DateOfBirth\\.Month').type('01');
        cy.get('#DateOfBirth\\.Year').type('1990');
        cy.get('#IsNinoSelected').click();

        cy.get('#NationalInsuranceNumber').type('ABCDE456C');
        cy.contains('Save and continue').click();

        cy.get('h2').should('include.text', 'There is a problem');
        cy.get('a').should('include.text', 'Enter a National Insurance number in the correct format');
    });

    it('Will return the correct error response if the user inputs a NI number is too long', () => {
        cy.completePrivateBetaSchoolCheck();
        cy.get('#FirstName').type('Tim');
        cy.get('#LastName').type('Smith');
        cy.get('#DateOfBirth\\.Day').type('01');
        cy.get('#DateOfBirth\\.Month').type('01');
        cy.get('#DateOfBirth\\.Year').type('1990');
        cy.get('#IsNinoSelected').click();

        cy.get('#NationalInsuranceNumber').type('0123456789');
        cy.contains('Save and continue').click();

        cy.get('h2').should('include.text', 'There is a problem');
        cy.get('a').should('include.text', 'Enter a National Insurance number in the correct format');
    });

    it('Allows a user to enter correct NI number after entering an incorrect one', () => {
        cy.completePrivateBetaSchoolCheck();
        cy.get('#FirstName').type('Tim');
        cy.get('#LastName').type('Smith');
        cy.get('#DateOfBirth\\.Day').type('01');
        cy.get('#DateOfBirth\\.Month').type('01');
        cy.get('#DateOfBirth\\.Year').type('1990');
        cy.get('#IsNinoSelected').click();

        cy.get('#NationalInsuranceNumber').type('0123456789');
        cy.contains('Save and continue').click();

        cy.get('h2').should('include.text', 'There is a problem');
        cy.get('li').should('include.text', 'Enter a National Insurance number in the correct format');

        cy.get('#NationalInsuranceNumber').clear().type('NN668767B');
        cy.contains('Save and continue').click();

        cy.url().should('include', '/Check/Loader');
        cy.get('.govuk-notification-banner__title').should('include.text', 'Check failed');

    })
});