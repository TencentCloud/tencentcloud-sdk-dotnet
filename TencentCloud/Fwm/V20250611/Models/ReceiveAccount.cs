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

    public class ReceiveAccount : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>租户 uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>租户名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nickname")]
        public string Nickname{ get; set; }

        /// <summary>
        /// <p>0=账号uin，1=账号组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiverType")]
        public long? ReceiverType{ get; set; }

        /// <summary>
        /// <p>只有ReceiverType 是 1 时 才返回账号列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Members")]
        public MemberInfo[] Members{ get; set; }

        /// <summary>
        /// <p>用户Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Nickname", this.Nickname);
            this.SetParamSimple(map, prefix + "ReceiverType", this.ReceiverType);
            this.SetParamArrayObj(map, prefix + "Members.", this.Members);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
        }
    }
}

