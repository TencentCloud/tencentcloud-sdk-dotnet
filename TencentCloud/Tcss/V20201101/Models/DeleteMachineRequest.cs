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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class DeleteMachineRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 客户端Uuid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// 超级节点唯一id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeUniqueIds")]
        public string[] NodeUniqueIds{ get; set; }

        /// <summary>
        /// uuid列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UUIDs")]
        public string[] UUIDs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamArraySimple(map, prefix + "NodeUniqueIds.", this.NodeUniqueIds);
            this.SetParamArraySimple(map, prefix + "UUIDs.", this.UUIDs);
        }
    }
}

