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

    public class ReduceInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 节点列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DelHosts")]
        public string[] DelHosts{ get; set; }

        /// <summary>
        /// 角色（MATER/CORE），MASTER 对应 FE，CORE对应BE
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 缩容后集群高可用类型：0：非高可用，1：读高可用，2：读写高可用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HaType")]
        public long? HaType{ get; set; }

        /// <summary>
        /// 前端鉴权使用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckAuth")]
        public bool? CheckAuth{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "DelHosts.", this.DelHosts);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "HaType", this.HaType);
            this.SetParamSimple(map, prefix + "CheckAuth", this.CheckAuth);
        }
    }
}

