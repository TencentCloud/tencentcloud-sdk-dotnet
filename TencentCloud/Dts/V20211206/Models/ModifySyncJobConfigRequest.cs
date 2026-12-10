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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class ModifySyncJobConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 同步任务ID，可通过[DescribeSyncJobs](https://cloud.tencent.com/document/product/571/82103)接口获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// 修改后的同步对象
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DynamicObjects")]
        public Objects DynamicObjects{ get; set; }

        /// <summary>
        /// 修改后的同步任务选项
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DynamicOptions")]
        public DynamicOptions DynamicOptions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamObj(map, prefix + "DynamicObjects.", this.DynamicObjects);
            this.SetParamObj(map, prefix + "DynamicOptions.", this.DynamicOptions);
        }
    }
}

