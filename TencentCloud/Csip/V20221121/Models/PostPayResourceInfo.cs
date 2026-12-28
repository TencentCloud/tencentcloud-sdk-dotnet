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

    public class PostPayResourceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 后付费模块
        /// 枚举值：
        /// COS_AUDIT_POST：对象存储异常检测后付费
        /// SKILL_SCAN_POST：Skill 安全检测后付费
        /// CONTAINER_POST：容器安全弹性扩容后付费
        /// CWP_POST：主机安全弹性扩容后付费
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// 后付费资源状态
        /// 枚举值：
        /// NOT_OPENED：未开通
        /// NORMAL：正常
        /// ISOLATED：隔离
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 后付费资源 ID。未开通时为空字符串。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// 资源开始时间。无资源或开始时间为空时返回 1970-01-01T00:00:00Z。
        /// 参数格式：YYYY-MM-DDTHH:mm:ssZ（ISO8601格式）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginTime")]
        public string BeginTime{ get; set; }

        /// <summary>
        /// 该资源当前已开通的计费项，正常与隔离状态均返回；未开通时为空数组。
        /// 后付费购买不限制计费项，是否生效取决于是否包含与预付费配置对应的预期项，可据此判断是否需要变配。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InquireKeys")]
        public string[] InquireKeys{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "BeginTime", this.BeginTime);
            this.SetParamArraySimple(map, prefix + "InquireKeys.", this.InquireKeys);
        }
    }
}

