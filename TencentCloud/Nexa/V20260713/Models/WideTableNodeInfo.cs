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

namespace TencentCloud.Nexa.V20260713.Models
{
    using System.Collections.Generic;

    public class WideTableNodeInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>节点名（pod 名）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        /// <p>节点 IP 地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// <p>节点状态（上游视角），如 running</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeStatus")]
        public string NodeStatus{ get; set; }

        /// <summary>
        /// <p>数据盘容量(GB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataDisk")]
        public long? DataDisk{ get; set; }

        /// <summary>
        /// <p>日志盘容量(GB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogDisk")]
        public long? LogDisk{ get; set; }

        /// <summary>
        /// <p>节点ID（上游 TDSQL-B 节点标识）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeId")]
        public string NodeId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "NodeStatus", this.NodeStatus);
            this.SetParamSimple(map, prefix + "DataDisk", this.DataDisk);
            this.SetParamSimple(map, prefix + "LogDisk", this.LogDisk);
            this.SetParamSimple(map, prefix + "NodeId", this.NodeId);
        }
    }
}

