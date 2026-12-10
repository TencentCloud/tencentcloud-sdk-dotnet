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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class GroupPod : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例名称(对应到kubernetes的pod名称)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodName")]
        public string PodName{ get; set; }

        /// <summary>
        /// 实例ID(对应到kubernetes的pod id)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodId")]
        public string PodId{ get; set; }

        /// <summary>
        /// 实例状态，请参考后面的实例以及容器的状态定义。启动中（pod 未 ready）：Starting；运行中：Running；异常：Abnormal；停止：Stopped；
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 实例处于当前状态的原因，例如容器下载镜像失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// 主机IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeIp")]
        public string NodeIp{ get; set; }

        /// <summary>
        /// 实例IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// 实例中容器的重启次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestartCount")]
        public long? RestartCount{ get; set; }

        /// <summary>
        /// 实例中已就绪容器的个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadyCount")]
        public long? ReadyCount{ get; set; }

        /// <summary>
        /// 运行时长，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Runtime")]
        public string Runtime{ get; set; }

        /// <summary>
        /// 实例启动时的时间戳，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// 服务实例状态，枚举值为：
        /// - `Starting`：启动中
        /// - `Running`：运行中
        /// - `Stopping`：停止中
        /// - `Stopped`: 已停止
        /// - `StopFailed`: 停止失败
        /// - `Abnormal`: 异常
        /// - `Unknown`: 未知
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceInstanceStatus")]
        public string ServiceInstanceStatus{ get; set; }

        /// <summary>
        /// 机器实例可使用状态，枚举值为：
        /// - `Starting`：启动中
        /// - `Running`：运行中
        /// - `Stopping`：停止中
        /// - `Stopped`: 已停止
        /// - `StopFailed`: 停止失败
        /// - `Abnormal`: 异常
        /// - `Unknown`: 未知
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceAvailableStatus")]
        public string InstanceAvailableStatus{ get; set; }

        /// <summary>
        /// 机器实例状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceStatus")]
        public string InstanceStatus{ get; set; }

        /// <summary>
        /// 节点实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeInstanceId")]
        public string NodeInstanceId{ get; set; }

        /// <summary>
        /// 预期副本数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecTotalCount")]
        public string SpecTotalCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PodName", this.PodName);
            this.SetParamSimple(map, prefix + "PodId", this.PodId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamSimple(map, prefix + "NodeIp", this.NodeIp);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "RestartCount", this.RestartCount);
            this.SetParamSimple(map, prefix + "ReadyCount", this.ReadyCount);
            this.SetParamSimple(map, prefix + "Runtime", this.Runtime);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "ServiceInstanceStatus", this.ServiceInstanceStatus);
            this.SetParamSimple(map, prefix + "InstanceAvailableStatus", this.InstanceAvailableStatus);
            this.SetParamSimple(map, prefix + "InstanceStatus", this.InstanceStatus);
            this.SetParamSimple(map, prefix + "NodeInstanceId", this.NodeInstanceId);
            this.SetParamSimple(map, prefix + "SpecTotalCount", this.SpecTotalCount);
        }
    }
}

