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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class ModifyUserBindWorkloadGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 需要绑定资源组的用户信息，如果一个账户拥有多个主机信息，需要将这些信息都传入
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindUsers")]
        public BindUser[] BindUsers{ get; set; }

        /// <summary>
        /// 修改前绑定的资源组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldWorkloadGroupName")]
        public string OldWorkloadGroupName{ get; set; }

        /// <summary>
        /// 修改后绑定的资源组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewWorkloadGroupName")]
        public string NewWorkloadGroupName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArrayObj(map, prefix + "BindUsers.", this.BindUsers);
            this.SetParamSimple(map, prefix + "OldWorkloadGroupName", this.OldWorkloadGroupName);
            this.SetParamSimple(map, prefix + "NewWorkloadGroupName", this.NewWorkloadGroupName);
        }
    }
}

