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

namespace TencentCloud.Eb.V20210416.Models
{
    using System.Collections.Generic;

    public class UpdateTransformationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 事件集ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventBusId")]
        public string EventBusId{ get; set; }

        /// <summary>
        /// 规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// 转换器id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransformationId")]
        public string TransformationId{ get; set; }

        /// <summary>
        /// 一个转换规则列表，当前仅限定一个
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Transformations")]
        public Transformation[] Transformations{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EventBusId", this.EventBusId);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "TransformationId", this.TransformationId);
            this.SetParamArrayObj(map, prefix + "Transformations.", this.Transformations);
        }
    }
}

