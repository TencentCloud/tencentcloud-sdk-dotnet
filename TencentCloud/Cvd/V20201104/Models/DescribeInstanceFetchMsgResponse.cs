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

namespace TencentCloud.Cvd.V20201104.Models
{
    using System.Collections.Generic;

    public class DescribeInstanceFetchMsgResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 桌面登录ticket状态描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FetchStatusTicket")]
        public string FetchStatusTicket{ get; set; }

        /// <summary>
        /// 桌面登录ticket描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FetchTicket")]
        public string FetchTicket{ get; set; }

        /// <summary>
        /// 桌面登录launch url
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FetchUrl")]
        public string FetchUrl{ get; set; }

        /// <summary>
        /// 桌面传输协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtocolVersion")]
        public string ProtocolVersion{ get; set; }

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
            this.SetParamSimple(map, prefix + "FetchStatusTicket", this.FetchStatusTicket);
            this.SetParamSimple(map, prefix + "FetchTicket", this.FetchTicket);
            this.SetParamSimple(map, prefix + "FetchUrl", this.FetchUrl);
            this.SetParamSimple(map, prefix + "ProtocolVersion", this.ProtocolVersion);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

