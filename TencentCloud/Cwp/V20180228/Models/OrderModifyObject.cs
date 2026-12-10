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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class OrderModifyObject : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资源ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// 新产品标识,这里支持PRO_VERSION 专业版,FLAGSHIP 旗舰版
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewSubProductCode")]
        public string NewSubProductCode{ get; set; }

        /// <summary>
        /// 扩容/缩容数,变配子产品忽略该参数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InquireNum")]
        public long? InquireNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "NewSubProductCode", this.NewSubProductCode);
            this.SetParamSimple(map, prefix + "InquireNum", this.InquireNum);
        }
    }
}

