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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class TaskAssetObject : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资产名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetName")]
        public string AssetName{ get; set; }

        /// <summary>
        /// 资产类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// 资产分类
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// ip/域名/资产id，数据库id等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Asset")]
        public string Asset{ get; set; }

        /// <summary>
        /// 地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 多云资产唯一id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Arn")]
        public string Arn{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetName", this.AssetName);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "Asset", this.Asset);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Arn", this.Arn);
        }
    }
}

