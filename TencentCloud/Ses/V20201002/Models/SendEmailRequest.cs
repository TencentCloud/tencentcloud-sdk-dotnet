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

namespace TencentCloud.Ses.V20201002.Models
{
    using System.Collections.Generic;

    public class SendEmailRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>发件人邮箱地址。不使用别名时请直接填写发件人邮箱地址，例如：noreply@mail.qcloud.com如需填写发件人别名时，请按照如下方式（注意别名与邮箱地址之间必须使用一个空格隔开）：别名+一个空格+&lt;邮箱地址&gt;，别名中不能带有冒号(:)。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FromEmailAddress")]
        public string FromEmailAddress{ get; set; }

        /// <summary>
        /// <p>邮件主题</p><p>当使用模版发送时，支持使用模版变量参数填充</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Subject")]
        public string Subject{ get; set; }

        /// <summary>
        /// <p>收信人邮箱地址，最多支持群发50人。注意：邮件内容会显示所有收件人地址，非群发邮件请多次调用API发送。<br>Destination/Cc/Bcc三个参数必须至少存在一个。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Destination")]
        public string[] Destination{ get; set; }

        /// <summary>
        /// <p>邮件的“回复”电子邮件地址。可以填写您能收到邮件的邮箱地址，可以是个人邮箱。如果不填，收件人的回复邮件将会发送失败。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplyToAddresses")]
        public string ReplyToAddresses{ get; set; }

        /// <summary>
        /// <p>抄送人邮箱地址，最多支持抄送20人。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cc")]
        public string[] Cc{ get; set; }

        /// <summary>
        /// <p>密送人邮箱地址，最多支持抄送20人,Bcc和Destination不能重复。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bcc")]
        public string[] Bcc{ get; set; }

        /// <summary>
        /// <p>使用模板发送时，填写模板相关参数。</p><blockquote class="rno-document-tips rno-document-tips-notice">    <div class="rno-document-tips-body">        <i class="rno-document-tip-icon"></i>        <div class="rno-document-tip-title">注意</div>        <div class="rno-document-tip-desc"><p>如您未申请过特殊配置，则该字段为必填</p></div>    </div></blockquote>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Template")]
        public Template Template{ get; set; }

        /// <summary>
        /// <p>已废弃</p><blockquote class="rno-document-tips rno-document-tips-notice">    <div class="rno-document-tips-body">        <i class="rno-document-tip-icon"></i>        <div class="rno-document-tip-title">说明</div>        <div class="rno-document-tip-desc"><p>仅部分历史上申请了特殊配置的客户需要使用。如您未申请过特殊配置，则不存在该字段。</p></div>    </div></blockquote>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Simple")]
        public Simple Simple{ get; set; }

        /// <summary>
        /// <p>需要发送附件时，填写附件相关参数。腾讯云接口请求最大支持 8M 的请求包，附件内容经过 Base64 预期扩大1.5倍，应该控制所有附件的总大小最大在 4M 以内，整体请求超出 8M 时接口会返回错误</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Attachments")]
        public Attachment[] Attachments{ get; set; }

        /// <summary>
        /// <p>退订链接选项</p><p>枚举值：</p><ul><li>0： 不加入退订链接</li><li>1： 简体中文</li><li>2： 英文</li><li>3： 繁体中文</li><li>4： 西班牙语</li><li>5： 法语</li><li>6： 德语</li><li>7： 日语</li><li>8： 韩语</li><li>9： 阿拉伯语</li><li>10： 泰语</li><li>11： 印尼语</li><li>12： 越南语</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unsubscribe")]
        public string Unsubscribe{ get; set; }

        /// <summary>
        /// <p>邮件触发类型 0:非触发类，默认类型，营销类邮件、非即时类邮件等选择此类型  1:触发类，验证码等即时发送类邮件，若邮件超过一定大小，系统会自动选择非触发类型通道</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerType")]
        public ulong? TriggerType{ get; set; }

        /// <summary>
        /// <p>smtp头中的Message-Id字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpMessageId")]
        public string SmtpMessageId{ get; set; }

        /// <summary>
        /// <p>smtp头中可以设置的其它字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpHeaders")]
        public string SmtpHeaders{ get; set; }

        /// <summary>
        /// <p>smtp头中的from字段，建议域名与FromEmailAddress保持一致</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeaderFrom")]
        public string HeaderFrom{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FromEmailAddress", this.FromEmailAddress);
            this.SetParamSimple(map, prefix + "Subject", this.Subject);
            this.SetParamArraySimple(map, prefix + "Destination.", this.Destination);
            this.SetParamSimple(map, prefix + "ReplyToAddresses", this.ReplyToAddresses);
            this.SetParamArraySimple(map, prefix + "Cc.", this.Cc);
            this.SetParamArraySimple(map, prefix + "Bcc.", this.Bcc);
            this.SetParamObj(map, prefix + "Template.", this.Template);
            this.SetParamObj(map, prefix + "Simple.", this.Simple);
            this.SetParamArrayObj(map, prefix + "Attachments.", this.Attachments);
            this.SetParamSimple(map, prefix + "Unsubscribe", this.Unsubscribe);
            this.SetParamSimple(map, prefix + "TriggerType", this.TriggerType);
            this.SetParamSimple(map, prefix + "SmtpMessageId", this.SmtpMessageId);
            this.SetParamSimple(map, prefix + "SmtpHeaders", this.SmtpHeaders);
            this.SetParamSimple(map, prefix + "HeaderFrom", this.HeaderFrom);
        }
    }
}

