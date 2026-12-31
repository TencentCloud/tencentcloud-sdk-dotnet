/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Fwm.V20250611.Models
{
    using System.Collections.Generic;

    public class AclTemplateReplica : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>成员信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Member")]
        public MemberInfo Member{ get; set; }

        /// <summary>
        /// <p>模板副本CFW侧uuid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CfwUuid")]
        public string CfwUuid{ get; set; }

        /// <summary>
        /// <p>模板副本CFW侧tmplId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CfwTmplId")]
        public string CfwTmplId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Member.", this.Member);
            this.SetParamSimple(map, prefix + "CfwUuid", this.CfwUuid);
            this.SetParamSimple(map, prefix + "CfwTmplId", this.CfwTmplId);
        }
    }
}

