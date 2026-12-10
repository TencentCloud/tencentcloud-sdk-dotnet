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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class WarmupConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 预热时长（秒）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmupDurationInSeconds")]
        public long? WarmupDurationInSeconds{ get; set; }

        /// <summary>
        /// 预热并发数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmupConcurrency")]
        public long? WarmupConcurrency{ get; set; }

        /// <summary>
        /// 预热数据集
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarmupDataset")]
        public WarmupDataset WarmupDataset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "WarmupDurationInSeconds", this.WarmupDurationInSeconds);
            this.SetParamSimple(map, prefix + "WarmupConcurrency", this.WarmupConcurrency);
            this.SetParamObj(map, prefix + "WarmupDataset.", this.WarmupDataset);
        }
    }
}

