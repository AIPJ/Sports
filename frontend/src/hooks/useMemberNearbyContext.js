import { useEffect, useState } from "react";
import { useAuth } from "@/context/AuthContext";
import { memberProfileApi } from "@/lib/api/memberProfile";

export function useMemberNearbyContext() {
  const { isMember, isAuthenticated } = useAuth();
  const [state, setState] = useState({ loading: true, pincode: null, active: false });

  useEffect(() => {
    if (!isAuthenticated || !isMember) {
      setState({ loading: false, pincode: null, active: false });
      return;
    }

    memberProfileApi
      .getMyProfile()
      .then((profile) =>
        setState({
          loading: false,
          pincode: profile.pincode || null,
          active: Boolean(profile.pincode),
        })
      )
      .catch(() => setState({ loading: false, pincode: null, active: false }));
  }, [isAuthenticated, isMember]);

  return state;
}
