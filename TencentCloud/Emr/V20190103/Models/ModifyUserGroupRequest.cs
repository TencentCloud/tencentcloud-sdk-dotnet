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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class ModifyUserGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群字符串ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>用户信息列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Users")]
        public string[] Users{ get; set; }

        /// <summary>
        /// <p>用户主组，cvm集群为必填参数，tke集群选填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserGroup")]
        public string UserGroup{ get; set; }

        /// <summary>
        /// <p>用户副组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Groups")]
        public string[] Groups{ get; set; }

        /// <summary>
        /// <p>备注</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "Users.", this.Users);
            this.SetParamSimple(map, prefix + "UserGroup", this.UserGroup);
            this.SetParamArraySimple(map, prefix + "Groups.", this.Groups);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
        }
    }
}

