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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class PortElement : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任意符合条件字符串
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 容器服务监听端口号
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceListenPort")]
        public long? ServiceListenPort{ get; set; }

        /// <summary>
        /// CLB监听暴露端口号
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicVisitPort")]
        public long? PublicVisitPort{ get; set; }

        /// <summary>
        /// 端口绑定状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindStatus")]
        public string BindStatus{ get; set; }

        /// <summary>
        /// 协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// 是否取消绑定 Clb
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnbindClb")]
        public bool? UnbindClb{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ServiceListenPort", this.ServiceListenPort);
            this.SetParamSimple(map, prefix + "PublicVisitPort", this.PublicVisitPort);
            this.SetParamSimple(map, prefix + "BindStatus", this.BindStatus);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "UnbindClb", this.UnbindClb);
        }
    }
}

