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

namespace TencentCloud.Bmlb.V20180625.Models
{
    using System.Collections.Generic;

    public class L4Backend : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 绑定类别（0代表黑石物理机，1代表虚拟机IP）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindType")]
        public long? BindType{ get; set; }

        /// <summary>
        /// 主机端口。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// 权重。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weight")]
        public long? Weight{ get; set; }

        /// <summary>
        /// 当前绑定关系的健康检查状态（Dead代表不健康，Alive代表健康）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 黑石物理机的主机ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 黑石物理机的别名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// 主机IP。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LanIp")]
        public string LanIp{ get; set; }

        /// <summary>
        /// 黑石物理机当前可以执行的操作。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operates")]
        public string[] Operates{ get; set; }

        /// <summary>
        /// 主机探测端口。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProbePort")]
        public long? ProbePort{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BindType", this.BindType);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "Weight", this.Weight);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "LanIp", this.LanIp);
            this.SetParamArraySimple(map, prefix + "Operates.", this.Operates);
            this.SetParamSimple(map, prefix + "ProbePort", this.ProbePort);
        }
    }
}

