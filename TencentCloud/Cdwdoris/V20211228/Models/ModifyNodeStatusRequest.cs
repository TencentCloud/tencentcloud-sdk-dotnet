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

    public class ModifyNodeStatusRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群ID，例如cdwch-xxxx
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 节点信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeInfos")]
        public NodeInfos[] NodeInfos{ get; set; }

        /// <summary>
        /// 节点操作
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationCode")]
        public string OperationCode{ get; set; }

        /// <summary>
        /// 超时时间（秒）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestartTimeOut")]
        public string RestartTimeOut{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArrayObj(map, prefix + "NodeInfos.", this.NodeInfos);
            this.SetParamSimple(map, prefix + "OperationCode", this.OperationCode);
            this.SetParamSimple(map, prefix + "RestartTimeOut", this.RestartTimeOut);
        }
    }
}

