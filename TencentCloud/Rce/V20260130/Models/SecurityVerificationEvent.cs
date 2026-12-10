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

namespace TencentCloud.Rce.V20260130.Models
{
    using System.Collections.Generic;

    public class SecurityVerificationEvent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>安全验证所处的事件类型</p><p>枚举值：</p><ul><li>register： 注册</li><li>login： 登录</li><li>modify_account： 修改账号</li><li>modify_password： 修改密码</li><li>create_order： 创建订单</li><li>transaction： 交易支付</li><li>modify_order： 修改订单</li><li>withdraw： 提现</li><li>add_promotion： 参加营销活动</li><li>redeem： 兑奖</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerificationEvent")]
        public string VerificationEvent{ get; set; }

        /// <summary>
        /// <p>安全验证类型，sms-短信、phone_call-电话、email-邮件、captcha-验证码、shared_knowledge-共享知识、face-人脸、fingerprint-指纹等</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerificationType")]
        public string VerificationType{ get; set; }

        /// <summary>
        /// <p>安全验证的内容，例如：用于验证的电话号码、邮件、验证码或者问题，当安全验证类型是sms、phone_call、email、captcha、shared_knowledge时输入</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerificationContent")]
        public string VerificationContent{ get; set; }

        /// <summary>
        /// <p>安全验证结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerificationResult")]
        public Result VerificationResult{ get; set; }

        /// <summary>
        /// <p>与RCE约定的定制化信息，为K:V 格式的对象数组，示例：[{&quot;Key&quot;: &quot;ApproverName&quot;, &quot;Value&quot;: &quot;bob&quot;},{&quot;Key&quot;:&quot;ApproverPhone&quot;,&quot;Value&quot;: &quot;+86131****5678&quot;}]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cust")]
        public Cust[] Cust{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VerificationEvent", this.VerificationEvent);
            this.SetParamSimple(map, prefix + "VerificationType", this.VerificationType);
            this.SetParamSimple(map, prefix + "VerificationContent", this.VerificationContent);
            this.SetParamObj(map, prefix + "VerificationResult.", this.VerificationResult);
            this.SetParamArrayObj(map, prefix + "Cust.", this.Cust);
        }
    }
}

