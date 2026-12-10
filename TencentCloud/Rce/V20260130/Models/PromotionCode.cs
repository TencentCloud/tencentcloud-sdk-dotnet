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

namespace TencentCloud.Rce.V20260130.Models
{
    using System.Collections.Generic;

    public class PromotionCode : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>活动码ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>活动码类型，例如：qrcode-二维码、barcode-条形码、miniprogram_code-小程序码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>活动码图片URL或链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageLink")]
        public string ImageLink{ get; set; }

        /// <summary>
        /// <p>营销活动码使用地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public Address Address{ get; set; }

        /// <summary>
        /// <p>营销活动码关联的商品</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public Item[] Items{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "ImageLink", this.ImageLink);
            this.SetParamObj(map, prefix + "Address.", this.Address);
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
        }
    }
}

