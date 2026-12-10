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

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class Electrocardiogram : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 心电图详情
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EcgDescription")]
        public EcgDescription EcgDescription{ get; set; }

        /// <summary>
        /// 心电图诊断
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EcgDiagnosis")]
        public EcgDiagnosis EcgDiagnosis{ get; set; }

        /// <summary>
        /// 数据在原PDF文件中的第几页
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public long? Page{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "EcgDescription.", this.EcgDescription);
            this.SetParamObj(map, prefix + "EcgDiagnosis.", this.EcgDiagnosis);
            this.SetParamSimple(map, prefix + "Page", this.Page);
        }
    }
}

