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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class SemanticSkippedOfflineItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>对象类型：METRIC / MODEL / DIMENSION / ENTITY</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemType")]
        public string ItemType{ get; set; }

        /// <summary>
        /// <p>对象ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemId")]
        public long? ItemId{ get; set; }

        /// <summary>
        /// <p>对象名称（label优先，name兜底），用于前端展示</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemName")]
        public string ItemName{ get; set; }

        /// <summary>
        /// <p>跳过原因（如「当前用户没有该指标的Manage权限，已跳过下线」），面向前端提示的可读文案</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ItemType", this.ItemType);
            this.SetParamSimple(map, prefix + "ItemId", this.ItemId);
            this.SetParamSimple(map, prefix + "ItemName", this.ItemName);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
        }
    }
}

