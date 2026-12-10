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

namespace TencentCloud.Bma.V20210624.Models
{
    using System.Collections.Generic;

    public class CreateCRTortRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 作品ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkId")]
        public long? WorkId{ get; set; }

        /// <summary>
        /// 侵权网址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TortURL")]
        public string TortURL{ get; set; }

        /// <summary>
        /// 侵权平台
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TortPlat")]
        public string TortPlat{ get; set; }

        /// <summary>
        /// 侵权标题
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TortTitle")]
        public string TortTitle{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WorkId", this.WorkId);
            this.SetParamSimple(map, prefix + "TortURL", this.TortURL);
            this.SetParamSimple(map, prefix + "TortPlat", this.TortPlat);
            this.SetParamSimple(map, prefix + "TortTitle", this.TortTitle);
        }
    }
}

