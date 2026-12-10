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

namespace TencentCloud.Gs.V20191118.Models
{
    using System.Collections.Generic;

    public class CreateSessionResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 服务端session信息，返回给JSSDK
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerSession")]
        public string ServerSession{ get; set; }

        /// <summary>
        /// 【已废弃】
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleNumber")]
        public string RoleNumber{ get; set; }

        /// <summary>
        /// 【互动云游】角色；Player表示玩家；Viewer表示观察者
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServerSession", this.ServerSession);
            this.SetParamSimple(map, prefix + "RoleNumber", this.RoleNumber);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

