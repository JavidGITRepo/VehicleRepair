import React, { useState,useEffect } from "react";
import ReactSelect from "react-select";
import {
  getUserPlanProcedures,
  addUserToProcedureToPlan
} from "../../../api/api";

const PlanProcedureItem = ({ procedure, users,planId }) => {
    const [selectedUsers, setSelectedUsers] = useState([]);

    useEffect(() => {
        (async () => {
          var userPlanProcedures = await getUserPlanProcedures(planId);
          var filteredUserPlanProcedures = userPlanProcedures.filter(pp => pp.planId == planId && pp.procedureId === procedure.procedureId);
          var userOptions = users.filter(p => filteredUserPlanProcedures.map(pp => pp.userId).includes(p.value));
          setSelectedUsers(userOptions);
        })();
      }, [planId]);

    const handleAssignUserToProcedure = async (e) => {
        setSelectedUsers(e);
        console.log(e);
        console.log(planId);
        console.log(procedure);
        await addUserToProcedureToPlan(planId, procedure.procedureId,e.map(i => i.value));
        setSelectedUsers((prevState) => {
            return [
                ...prevState,
            ];
        });
    };

    const removeUsers = async (planId,procedureId) => {
        await addUserToProcedureToPlan(planId, procedureId,[]);
        setSelectedUsers(() => {
            return [];
        });
    }
    return (
        <div className="py-2">
            <div>
                {procedure.procedureTitle}
            </div>

            <ReactSelect
                className="mt-2"
                placeholder="Select User to Assign"
                isMulti={true}
                options={users}
                value={selectedUsers}
                onChange={(e) => handleAssignUserToProcedure(e)}
            />
            <button className="btn btn-sm btn-primary mt-2" onClick={() => removeUsers(planId,procedure.procedureId)}>Remove User(s)</button>
        </div>
    );
};

export default PlanProcedureItem;
