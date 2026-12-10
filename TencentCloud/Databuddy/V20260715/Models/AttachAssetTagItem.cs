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

    public class AttachAssetTagItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资产类型（必填），如 TABLE、VIEW 等；来源：SearchAsset 返回的 Items[].AssetType
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// 资产全局ID（必填）；来源：SearchAsset 返回的 Items[].AssetGuid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetGuid")]
        public string AssetGuid{ get; set; }

        /// <summary>
        /// 资产级标签列表（可选），单个资产上限50个
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public AttachTagInfo[] Tags{ get; set; }

        /// <summary>
        /// 字段级标签列表（可选），TagId=-1时视为清除标记
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldTags")]
        public AssetFieldTagInfo[] FieldTags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "AssetGuid", this.AssetGuid);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "FieldTags.", this.FieldTags);
        }
    }
}

