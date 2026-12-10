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

namespace TencentCloud.Batch.V20170312.Models
{
    using System.Collections.Generic;

    public class ComputeEnvCreateInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 计算环境 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// 计算环境名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvName")]
        public string EnvName{ get; set; }

        /// <summary>
        /// 计算环境描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvDescription")]
        public string EnvDescription{ get; set; }

        /// <summary>
        /// 计算环境类型，仅支持“MANAGED”类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvType")]
        public string EnvType{ get; set; }

        /// <summary>
        /// 计算环境参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvData")]
        public EnvData EnvData{ get; set; }

        /// <summary>
        /// 数据盘挂载选项
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountDataDisks")]
        public MountDataDisk[] MountDataDisks{ get; set; }

        /// <summary>
        /// 输入映射
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputMappings")]
        public InputMapping[] InputMappings{ get; set; }

        /// <summary>
        /// 授权信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Authentications")]
        public Authentication[] Authentications{ get; set; }

        /// <summary>
        /// 通知信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Notifications")]
        public Notification[] Notifications{ get; set; }

        /// <summary>
        /// 计算节点期望个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DesiredComputeNodeCount")]
        public ulong? DesiredComputeNodeCount{ get; set; }

        /// <summary>
        /// 计算环境标签列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamSimple(map, prefix + "EnvName", this.EnvName);
            this.SetParamSimple(map, prefix + "EnvDescription", this.EnvDescription);
            this.SetParamSimple(map, prefix + "EnvType", this.EnvType);
            this.SetParamObj(map, prefix + "EnvData.", this.EnvData);
            this.SetParamArrayObj(map, prefix + "MountDataDisks.", this.MountDataDisks);
            this.SetParamArrayObj(map, prefix + "InputMappings.", this.InputMappings);
            this.SetParamArrayObj(map, prefix + "Authentications.", this.Authentications);
            this.SetParamArrayObj(map, prefix + "Notifications.", this.Notifications);
            this.SetParamSimple(map, prefix + "DesiredComputeNodeCount", this.DesiredComputeNodeCount);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

