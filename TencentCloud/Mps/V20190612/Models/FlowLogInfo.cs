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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class FlowLogInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>时间戳，单位为秒。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public long? Timestamp{ get; set; }

        /// <summary>
        /// <p>输入输出类型（input/output）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>输入或输出Id。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputOutputId")]
        public string InputOutputId{ get; set; }

        /// <summary>
        /// <p>协议。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>事件代码。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventCode")]
        public string EventCode{ get; set; }

        /// <summary>
        /// <p>事件信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventMessage")]
        public string EventMessage{ get; set; }

        /// <summary>
        /// <p>对端IP。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteIp")]
        public string RemoteIp{ get; set; }

        /// <summary>
        /// <p>对端端口。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemotePort")]
        public string RemotePort{ get; set; }

        /// <summary>
        /// <p>主备通道，0为主通道，1为备通道。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pipeline")]
        public string Pipeline{ get; set; }

        /// <summary>
        /// <p>输入或输出的名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputOutputName")]
        public string InputOutputName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "InputOutputId", this.InputOutputId);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "EventCode", this.EventCode);
            this.SetParamSimple(map, prefix + "EventMessage", this.EventMessage);
            this.SetParamSimple(map, prefix + "RemoteIp", this.RemoteIp);
            this.SetParamSimple(map, prefix + "RemotePort", this.RemotePort);
            this.SetParamSimple(map, prefix + "Pipeline", this.Pipeline);
            this.SetParamSimple(map, prefix + "InputOutputName", this.InputOutputName);
        }
    }
}

