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

namespace TencentCloud.Workbuddyenterprise.V20260709.Models
{
    using System.Collections.Generic;

    public class ModifyAgentSessionResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 会话 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// 修改后的会话名称（已去除首尾空白）；只改配置时回显会话当前名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionName")]
        public string SessionName{ get; set; }

        /// <summary>
        /// 本次请求的 SessionConfig 是否已被服务端处理；请求带了配置且处理成功时为 true，未携带配置时缺省
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionConfigProcessed")]
        public bool? SessionConfigProcessed{ get; set; }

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
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "SessionName", this.SessionName);
            this.SetParamSimple(map, prefix + "SessionConfigProcessed", this.SessionConfigProcessed);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

