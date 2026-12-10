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

namespace TencentCloud.Cms.V20190321.Models
{
    using System.Collections.Generic;

    public class ImagePornDetect : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 恶意类型
        /// 100：正常
        /// 20002：色情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EvilType")]
        public long? EvilType{ get; set; }

        /// <summary>
        /// 处置判定 0：正常 1：可疑
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitFlag")]
        public long? HitFlag{ get; set; }

        /// <summary>
        /// 关键词明细
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keywords")]
        public string[] Keywords{ get; set; }

        /// <summary>
        /// 色情标签：色情特征中文描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public string[] Labels{ get; set; }

        /// <summary>
        /// 色情分：分值范围 0-100，分数越高色情倾向越明显
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Score")]
        public long? Score{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EvilType", this.EvilType);
            this.SetParamSimple(map, prefix + "HitFlag", this.HitFlag);
            this.SetParamArraySimple(map, prefix + "Keywords.", this.Keywords);
            this.SetParamArraySimple(map, prefix + "Labels.", this.Labels);
            this.SetParamSimple(map, prefix + "Score", this.Score);
        }
    }
}

