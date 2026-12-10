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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class ModifyPrivilege : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>要修改的数据库对象及权限列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabasePrivilege")]
        public DatabasePrivilege DatabasePrivilege{ get; set; }

        /// <summary>
        /// <p>修改的方式，当前仅支持grantObject、revokeObject、alterRole、grantRole、revoke，当前仅支持grantObject、revokeObject、alterRole、grantRole、revokeRole。gRole。grantObject代表授权、revokeObject代表收回权、alterRole代表修改账号类型、grantRole代表加入对应角色、revokeRole 代表移出对应角色。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyType")]
        public string ModifyType{ get; set; }

        /// <summary>
        /// <p>当ModifyType为revokeObject才需要此参数，参数为true时，撤销权限会级联撤销。默认为false。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCascade")]
        public bool? IsCascade{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "DatabasePrivilege.", this.DatabasePrivilege);
            this.SetParamSimple(map, prefix + "ModifyType", this.ModifyType);
            this.SetParamSimple(map, prefix + "IsCascade", this.IsCascade);
        }
    }
}

