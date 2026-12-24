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

    public class LogAnalysisProductCategory : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 产品名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// 产品名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// 产品分类
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCategory")]
        public string LogCategory{ get; set; }

        /// <summary>
        /// 产品分类名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogCategoryName")]
        public string LogCategoryName{ get; set; }

        /// <summary>
        /// 产品子分类
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogSubCategory")]
        public KeyValue[] LogSubCategory{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "LogCategory", this.LogCategory);
            this.SetParamSimple(map, prefix + "LogCategoryName", this.LogCategoryName);
            this.SetParamArrayObj(map, prefix + "LogSubCategory.", this.LogSubCategory);
        }
    }
}

