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

    public class InternalMedicineRespiratorySystem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 呼吸系统总体描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public KeyValueItem Text{ get; set; }

        /// <summary>
        /// 胸廓
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Thoracic")]
        public KeyValueItem Thoracic{ get; set; }

        /// <summary>
        /// 痰量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sputum")]
        public KeyValueItem Sputum{ get; set; }

        /// <summary>
        /// 肺部叩诊
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LungPercussion")]
        public KeyValueItem LungPercussion{ get; set; }

        /// <summary>
        /// 肺部听诊其他
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LungAuscultation")]
        public KeyValueItem[] LungAuscultation{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Text.", this.Text);
            this.SetParamObj(map, prefix + "Thoracic.", this.Thoracic);
            this.SetParamObj(map, prefix + "Sputum.", this.Sputum);
            this.SetParamObj(map, prefix + "LungPercussion.", this.LungPercussion);
            this.SetParamArrayObj(map, prefix + "LungAuscultation.", this.LungAuscultation);
        }
    }
}

