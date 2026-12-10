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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class UpdateLogstashInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 实例节点数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeNum")]
        public ulong? NodeNum{ get; set; }

        /// <summary>
        /// 实例YML配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("YMLConfig")]
        public string YMLConfig{ get; set; }

        /// <summary>
        /// 客户自定义dns配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserDnsIp")]
        public string UserDnsIp{ get; set; }

        /// <summary>
        /// 实例绑定的ES集群信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindedES")]
        public LogstashBindedES BindedES{ get; set; }

        /// <summary>
        /// 实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// 扩展文件列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtendedFiles")]
        public LogstashExtendedFile[] ExtendedFiles{ get; set; }

        /// <summary>
        /// 实例规格
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeType")]
        public string NodeType{ get; set; }

        /// <summary>
        /// 节点磁盘容量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public ulong? DiskSize{ get; set; }

        /// <summary>
        /// 可维护时间段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperationDuration")]
        public OperationDurationUpdated OperationDuration{ get; set; }

        /// <summary>
        /// 多可用区部署
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiZoneInfo")]
        public ZoneDetail[] MultiZoneInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "NodeNum", this.NodeNum);
            this.SetParamSimple(map, prefix + "YMLConfig", this.YMLConfig);
            this.SetParamSimple(map, prefix + "UserDnsIp", this.UserDnsIp);
            this.SetParamObj(map, prefix + "BindedES.", this.BindedES);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamArrayObj(map, prefix + "ExtendedFiles.", this.ExtendedFiles);
            this.SetParamSimple(map, prefix + "NodeType", this.NodeType);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamObj(map, prefix + "OperationDuration.", this.OperationDuration);
            this.SetParamArrayObj(map, prefix + "MultiZoneInfo.", this.MultiZoneInfo);
        }
    }
}

