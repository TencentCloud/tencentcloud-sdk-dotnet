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

namespace TencentCloud.Alb.V20251030.Models
{
    using System.Collections.Generic;

    public class RuleAction : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>转发动作执行顺序，不能重复，按从小到大顺序执行。取值范围：1 ~ 50000。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public long? Order{ get; set; }

        /// <summary>
        /// <p>转发动作类型。转发动作必选包含TargetGroup,Redirect,FixedResponse其中一个，并且执行顺序放在最后。</p><p>枚举值：</p><ul><li>TargetGroup： 转发至目标组</li><li>Redirect： 重定向</li><li>FixedResponse： 返回固定内容</li><li>Rewrite： 重写</li><li>InsertHeader： 写入HTTP Header</li><li>RemoveHeader： 删除HTTP Header</li><li>Cors： 跨域</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>固定响应内容配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixedResponseConfig")]
        public FixedResponseInfo FixedResponseConfig{ get; set; }

        /// <summary>
        /// <p>插入HTTP Header配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InsertHeaderConfig")]
        public InsertHTTPHeaderInfo InsertHeaderConfig{ get; set; }

        /// <summary>
        /// <p>重定向配置。除HttpCode外，其他配置不能都使用默认值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedirectConfig")]
        public HTTPRedirectInfo RedirectConfig{ get; set; }

        /// <summary>
        /// <p>删除HTTP Header配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoveHeaderConfig")]
        public RemoveHTTPHeaderInfo RemoveHeaderConfig{ get; set; }

        /// <summary>
        /// <p>重写配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RewriteConfig")]
        public HTTPRewriteInfo RewriteConfig{ get; set; }

        /// <summary>
        /// <p>转发目标组配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetGroupConfig")]
        public TargetGroupConfig TargetGroupConfig{ get; set; }

        /// <summary>
        /// <p>CORS跨域配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CorsConfig")]
        public CorsConfig CorsConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "FixedResponseConfig.", this.FixedResponseConfig);
            this.SetParamObj(map, prefix + "InsertHeaderConfig.", this.InsertHeaderConfig);
            this.SetParamObj(map, prefix + "RedirectConfig.", this.RedirectConfig);
            this.SetParamObj(map, prefix + "RemoveHeaderConfig.", this.RemoveHeaderConfig);
            this.SetParamObj(map, prefix + "RewriteConfig.", this.RewriteConfig);
            this.SetParamObj(map, prefix + "TargetGroupConfig.", this.TargetGroupConfig);
            this.SetParamObj(map, prefix + "CorsConfig.", this.CorsConfig);
        }
    }
}

