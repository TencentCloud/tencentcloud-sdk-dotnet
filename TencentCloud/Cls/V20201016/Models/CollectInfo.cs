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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class CollectInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 采集类型，必填。同一采集配置中每种类型最多出现一次。0：Pod 元数据；1：Pod Label；2：节点元数据；3：指定 Node Label。2 和 3 仅适用于容器标准输出（container_stdout）和容器文件（container_file）采集，不支持主机文件（host_file）采集。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public ulong? Type{ get; set; }

        /// <summary>
        /// 该类型要采集的配置项，同一类型中的 Name 不可重复。
        /// - Type=0：指定 Pod 元数据，列表不能为空。
        /// - Type=1：空列表表示选择所有 Pod Label；按名称指定时最多 10 个。
        /// - Type=2：选择 1～3 项节点元数据。
        /// - Type=3：指定 1～30 个 Node Label Key，不支持以空列表表示选择全部。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CollectConfigs")]
        public CollectConfig[] CollectConfigs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "CollectConfigs.", this.CollectConfigs);
        }
    }
}

